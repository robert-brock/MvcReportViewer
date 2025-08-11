using System.Configuration;

namespace MvcReportViewer.Configuration
{
    public class ReportViewerConfiguration
    {
        public static MvcReportViewerSettings ReportViewerSettings { get; set; }

        public ReportViewerConfiguration()
        {
            ////_settings = ConfigurationManager.GetSection(configSection) as MvcReportViewerSettings;

            ////TODO may be simplest to update this to read from some credentials set the consuming projects settings class
            //MvcReportViewerSettings mvcReportViewerSettings = new MvcReportViewerSettings(); //TODO where the constructor sets the values
            //_settings = mvcReportViewerSettings;
        }

        public ReportViewerConfiguration(MvcReportViewerSettings mvcReportViewerSettings)
        {
            ReportViewerSettings = mvcReportViewerSettings;
        }



        public string ReportServerUrl => ReportViewerSettings != null
            ? ReportViewerSettings.ReportServerUrl
            : ConfigurationManager.AppSettings["MvcReportViewer.ReportServerUrl"];

        public string Username => ReportViewerSettings != null
            ? ReportViewerSettings.Username
            : ConfigurationManager.AppSettings["MvcReportViewer.Username"];

        public string Password => ReportViewerSettings != null
            ? ReportViewerSettings.Password
            : ConfigurationManager.AppSettings["MvcReportViewer.Password"];

        public string AspxViewer => ReportViewerSettings != null
            ? ReportViewerSettings.AspxViewer
            : ConfigurationManager.AppSettings["MvcReportViewer.AspxViewer"];

        public string AspxViewerJavaScript => ReportViewerSettings != null
            ? ReportViewerSettings.AspxViewerJavaScript
            : ConfigurationManager.AppSettings["MvcReportViewer.AspxViewerJavaScript"];

        public string ErrorPage => ReportViewerSettings != null
            ? ReportViewerSettings.ErrorPage
            : ConfigurationManager.AppSettings["MvcReportViewer.ErrorPage"];

        public bool ShowErrorPage => ReportViewerSettings?.ShowErrorPage ?? ReadBoolConfig("MvcReportViewer.ShowErrorPage");

        // ReSharper disable once InconsistentNaming
        public bool IsAzureSSRS => ReportViewerSettings?.IsAzureSSRS ?? ReadBoolConfig("MvcReportViewer.IsAzureSSRS");

        public bool EncryptParameters => ReportViewerSettings?.EncryptParameters ?? ReadBoolConfig("MvcReportViewer.EncryptParameters");

        public string LocalDataSourceProvider => ReportViewerSettings != null
            ? ReportViewerSettings.LocalDataSourceProvider
            : ConfigurationManager.AppSettings["MvcReportViewer.LocalDataSourceProvider"];

        private static bool ReadBoolConfig(string config)
        {
            string strValue = ConfigurationManager.AppSettings[config];

            bool value;
            return bool.TryParse(strValue, out value) && value;
        }
    }
}
