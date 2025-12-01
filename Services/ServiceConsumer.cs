using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomDIContainer.Services
{
    public class ServiceConsumer
    {
        public SomeService _someService;
        public ServiceConsumer(SomeService someService)
        {
            _someService = someService;
        }

        public void ConsumeServiceAction()
        {
            Console.WriteLine("Consuming SomeService action...");
        }
    }
}
