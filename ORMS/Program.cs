using System;
using System.Data;
using System.Windows.Forms;
using ORMS.Application.Interfaces;
using ORMS.Application.Services;
using ORMS.Domain.Interfaces;
using ORMS.Infrastructure.Database;
using ORMS.Infrastructure.Repositories;
using ORMS.UI.Forms;
using ORMS.UI.Sub_Category;
using ORMS.UI.User_Controls;
using WinForms = System.Windows.Forms.Application;

namespace ORMS.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            WinForms.EnableVisualStyles();
            WinForms.SetCompatibleTextRenderingDefault(false);

            string connectionString;

            using (var connectForm = new form_Connect())
            {
                if (connectForm.ShowDialog() != DialogResult.OK)
                    return; // user hit Exit, or couldn't locate a valid DB — app closes cleanly

                connectionString = connectForm.ConnectionString;
            }

            // Singleton initialized ONLY after a working connection string is confirmed
            SqliteConnectionFactory.Initialize(connectionString);
            IDbConnectionFactory connectionFactory = SqliteConnectionFactory.Instance;

            IUserRepository userRepository = new UserRepository(connectionFactory);
            IUserService userService = new UserService(userRepository);

            IProjectRepository projectRepository = new ProjectRepository(connectionFactory);
            IProjectService projectService = new ProjectService(projectRepository);

            ICustomerRepository customerRepository = new CustomerRepository(connectionFactory);
            ICustomerService customerService = new CustomerService(customerRepository, projectRepository);

            IOrderReceiptRepository orderReceiptRepository = new OrderReceiptRepository(connectionFactory);
            IOrderReceiptService orderReceiptService = new OrderReceiptService(orderReceiptRepository);

            IPaymentTypeRepository paymentTypeRepository = new PaymentTypeRepository(connectionFactory);
            IPaymentTypeService paymentTypeService = new PaymentTypeService(paymentTypeRepository);

            IAuditRepository auditRepository = new AuditRepository(connectionFactory);
            IAuditService auditService = new AuditService(auditRepository);

            IParameterRepository parameterRepository = new ParameterRepository(connectionFactory);
            IParameterFormatRepository parameterFormatRepository = new ParameterFormatRepository(connectionFactory);
            IParameterService parameterService = new ParameterService(parameterRepository, parameterFormatRepository, auditService);

            using (var loginForm = new form_Login(userService))
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    var subCustomer = new sub_Customer(customerService, projectService);
                    var subOrderReceipt = new sub_OrderReceipt(orderReceiptService);
                    var subPayment = new sub_Payment(paymentTypeService);
                    var subProject = new sub_Project(projectService);

                    var subUser = new sub_User(userService);

                    var ucMasterlist = new uc_Masterlist(subCustomer, subOrderReceipt, subPayment, subProject);
                    var ucTransaction = new uc_Transaction();
                    var ucReports = new uc_Reports();
                    var ucSettings = new uc_Settings(subUser);

                    WinForms.Run(new form_Main(ucMasterlist, ucTransaction, ucReports, ucSettings));
                }
            }
        }
    }
}