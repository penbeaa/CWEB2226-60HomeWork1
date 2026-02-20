using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Ninject;
using Moq;
using GadgetHub.Domain.Abstract;
using GadgetHub.Domain.Entities;


namespace GadgetHub.WebUI.Infrastructure
{
    public class NinjectDependencyResolver : IDependencyResolver
    {
        private IKernel mykernel;

        public NinjectDependencyResolver(IKernel kernelParam)
        {

            mykernel = kernelParam;
            AddBindings();
        }

        public object GetService(Type myserviceType)
        {
            return mykernel.TryGet(myserviceType);
        }

        public IEnumerable<object> GetServices(Type myserviceType)
        {
            return mykernel.GetAll(myserviceType);
        }
     
        private void AddBindings()
        {
            Mock<IGadgetRepository> myMock = new Mock<IGadgetRepository>();
            myMock.Setup(m => m.Gadgets).Returns(new List<Gadget>
            {
                new Gadget { Name = "StartPhones", Description = "Entry-level smartphones category" },
                new Gadget { Name = "iPhone", Price = 150, Description = "Apple smartphone with iOS operating system" },
                new Gadget { Name = "Samsung", Price = 151, Description = "Samsung Galaxy Android smartphone" },
                new Gadget { Name = "Xiaomi", Price = 140, Description = "Affordable Android smartphone with modern features" },

       
                new Gadget { Name = "Laptops", Description = "High-performance portable computers category" },
                new Gadget { Name = "Apple", Price = 1200, Description = "MacBook laptop with macOS system" },
                new Gadget { Name = "Dell", Price = 1000, Description = "Dell business and gaming laptop" },
                new Gadget { Name = "Lenovo", Price = 1900, Description = "Lenovo performance laptop for professionals" },

       
                new Gadget { Name = "Wearables", Description = "Smart wearable technology devices category" },
                new Gadget { Name = "AppleWatch", Price = 300, Description = "Apple smartwatch with health tracking features" },
                new Gadget { Name = "SmartRings", Price = 460, Description = "Smart ring device for activity and sleep tracking" },
                new Gadget { Name = "FitnessTracker", Price = 500, Description = "Wearable device to monitor fitness and health metrics" },

        
                new Gadget { Name = "Accessories", Description = "Mobile and device accessories category" },
                new Gadget { Name = "PhoneCases", Price = 10, Description = "Protective cases for smartphones" },
                new Gadget { Name = "WatchCases", Price = 10, Description = "Protective cases for smartwatches" },
                new Gadget { Name = "ScreenProtectors", Price = 15, Description = "Tempered glass screen protectors" },
                new Gadget { Name = "PhoneMounts", Price = 25, Description = "Car and desk mounts for smartphones" }
    });
            mykernel.Bind<IGadgetRepository>().ToConstant(myMock.Object);
        }


    }
}