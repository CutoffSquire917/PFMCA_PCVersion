using PFMCA_PCVersion.Service.Interfaces;
using PFMCA_PCVersion.Service.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFMCA_PCVersion.Servis
{
    public class PFMCA_Service
    {
        public delegate void PageFinishedHandler(IPage? newPage);

        public List<IPage> Pages { get; set; }
        public List<IPage> HidePages { get; set; }
        private IPage CurrentPage { get; set; } = null!;
        private MainPage _mainPage { get; set; } = null!;

        public bool IsEnd { get; set; } = false;

        public PFMCA_Service() {
            Pages = new List<IPage>
            {
                new UserPage(),
                new AccountPage(),
                new TransactionPage(),
                new CategoryPage(),
            };
            HidePages = new List<IPage>
            {
                new AddUserPage(),
                new AddAccountPage(),
                new AddTransactionPage(),
                new AddCategoryPage(),
            };

            foreach (var page in Pages)
            {
                page.PageFinished += SetNewPage;
            }
            foreach (var hidePage in HidePages)
            {
                hidePage.PageFinished += SetNewPage;
            }

            _mainPage = new MainPage();
            _mainPage.SetPages(Pages);
            _mainPage.PageFinished += SetNewPage;

            SetNewPage(_mainPage);
        }

        public void SetNewPage(IPage? _newPage)
        {
            if (_newPage == null)
            {
                CurrentPage = _mainPage;
                return;
            }
            else if (_newPage.GetType() == typeof(ExitEndingPage)) {
                _newPage.RunPage();
                IsEnd = true;
                return;
            }
            CurrentPage = _newPage;
        }

        public IPage GetCurrentPage() => CurrentPage;
        
        public void Run()
        {
            CurrentPage.RunPage();
        }
    }
}
