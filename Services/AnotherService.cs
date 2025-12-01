using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomDIContainer.Services
{
    public class AnotherService
    {
        private readonly SomeService _someService;
        
        public AnotherService(SomeService someService)
        {
            _someService = someService;
        }
        public void AnotherAction()
        {
            Console.WriteLine("Action performed by AnotherService.");
            Console.WriteLine("Now calling SomeService from AnotherService...");
            _someService.SomeAction();
        }
    }
}
