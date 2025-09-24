using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PFMCA_PCVersion.Servis.PFMCA_Service;

namespace PFMCA_PCVersion.Service.Interfaces
{
    public interface IPage
    {
        event PageFinishedHandler? PageFinished;

        public string PageName { get; set; }
        
        void RunPage();
    }
}
