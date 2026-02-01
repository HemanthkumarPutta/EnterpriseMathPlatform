using MathService.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace MathService.WindowsService.Services
{
    public static class MathServiceClient
    {
        public static IMathService Create()
        {
            ChannelFactory<IMathService> factory = new ChannelFactory<IMathService>(
                new BasicHttpBinding(), new EndpointAddress("http://localhost:9000/MathEngine") );
            return factory.CreateChannel();
        }
    }
}
