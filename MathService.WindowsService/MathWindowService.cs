using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using MathService.Contracts;
using MathService.Engine;

namespace MathService.WindowsService
{
    public partial class MathWindowService : ServiceBase
    {
        private ServiceHost _host;
        private MathJobScheduler _scheduler;
        public MathWindowService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            _scheduler = new MathJobScheduler();
            _scheduler.Start();

            Uri host = new Uri("http://localhost:9000/MathEngine");
            _host = new ServiceHost(typeof(MathService.Engine.MathService), host);
            _host.AddServiceEndpoint
                (
                typeof(IMathService),
                new BasicHttpBinding(),
                ""
                );
            ServiceMetadataBehavior smb = new ServiceMetadataBehavior
            {
                HttpGetEnabled = true
            };
            _host.Description.Behaviors.Add( smb );
            _host.Open();
        }

        protected override void OnStop()
        {
            _scheduler?.Stop();
            _host?.Close();
        }
    }
}
