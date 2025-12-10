using Accounting.UIAcc.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.UIAcc.FormBases
{
    public class BaseForm : Form
    {
        protected readonly UserSession _userSession;
        public BaseForm(UserSession userSession)
        {
            _userSession = userSession;
            
        }
        public BaseForm()
        {
            
        }
    }
}
