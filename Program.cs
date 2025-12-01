using CustomDIContainer;
using CustomDIContainer.Services;

DependancyContainer container = new DependancyContainer();
DependancyResolver resolver = new DependancyResolver(container);

container.AddSingleton(typeof(ParentService));
container.AddTransient(typeof(SomeService));
container.AddSingleton(typeof(AnotherService));
container.AddSingleton(typeof(ServiceConsumer));

SomeService someService = resolver.GetService<SomeService>();
someService.id = 2;
someService.SomeAction();

SomeService someService1 = resolver.GetService<SomeService>();

AnotherService anotherService = resolver.GetService<AnotherService>();
anotherService.AnotherAction();

ServiceConsumer consumer = resolver.GetService<ServiceConsumer>();
consumer.ConsumeServiceAction();

