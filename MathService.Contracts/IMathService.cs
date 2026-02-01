using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;

namespace MathService.Contracts
{
    [ServiceContract]
    public interface IMathService
    {
        [OperationContract]
        int Add(int a, int b);
        [OperationContract]
        int Subtract(int a, int b);
        [OperationContract]
        int Multiply(int a, int b);
        [OperationContract]
        double Divide(int a, int b);
        [OperationContract]
        string GetServiceInfo();
    }
}
