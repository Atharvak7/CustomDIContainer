using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomDIContainer.Services
{
    public class SomeService
    {
        private readonly ParentService _parentService;
        public int id = 1;
        public SomeService(ParentService parentService)
        {
            _parentService = parentService;
        }
        public void SomeAction()
        {
            Console.WriteLine("Action performed by SomeService.");
            _parentService.ParentAction();
        }
    }
}
