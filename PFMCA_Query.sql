
USE [PFMCA_DataBase]
GO

CREATE PROCEDURE TransferMoney
    @FromAccountId UNIQUEIDENTIFIER,
    @ToAccountId UNIQUEIDENTIFIER,
    @Amount DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;
        IF @Amount <= 0
        BEGIN
            RAISERROR('Sum must not to be zero', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        DECLARE @Balance DECIMAL(18,2);
        SELECT @Balance = Balance FROM Accounts WHERE Id = @FromAccountId;

        IF @Balance IS NULL
        BEGIN
            RAISERROR('Sender account not found', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF @Balance < @Amount
        BEGIN
            RAISERROR('Insufficient funds', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        UPDATE Accounts
        SET Balance = Balance - @Amount
        WHERE Id = @FromAccountId;

        IF NOT EXISTS (SELECT 1 FROM Accounts WHERE Id = @ToAccountId)
        BEGIN
            RAISERROR('The recipient`s account was not found', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        UPDATE Accounts
        SET Balance = Balance + @Amount
        WHERE Id = @ToAccountId;

        COMMIT TRANSACTION;
        PRINT 'Перевод выполнен успешно.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR('Error: %s', 16, 1, @ErrorMessage);
    END CATCH
END;
