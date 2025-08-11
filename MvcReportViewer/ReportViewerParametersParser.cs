using System;
using System.Collections.Specialized;
using Microsoft.Reporting.WebForms;
using System.Web;
using MvcReportViewer.Configuration;
using Newtonsoft.Json;

namespace MvcReportViewer
{
    internal class ReportViewerParametersParser
    {
        private static readonly ReportViewerConfiguration Config = new ReportViewerConfiguration();

        public ReportViewerParameters Parse(NameValueCollection queryString)
        {
            if (queryString == null)
            {
                throw new ArgumentNullException(nameof(queryString));
            }

            bool isEncrypted = CheckEncryption(ref queryString);

            ControlSettingsManager settinsManager = new ControlSettingsManager(isEncrypted);

            ReportViewerParameters parameters = InitializeDefaults();
            ResetDefaultCredentials(queryString, parameters);
            parameters.ControlSettings = settinsManager.Deserialize(queryString);

            foreach (string key in queryString.AllKeys)
            {
                string urlParam = queryString[key];
                if (key.EqualsIgnoreCase(UriParameters.ReportPath))
                {
                    parameters.ReportPath = isEncrypted ? SecurityUtil.Decrypt(urlParam) : urlParam;
                }
                else if (key.EqualsIgnoreCase(UriParameters.ControlId))
                {
                    string parameter = isEncrypted ? SecurityUtil.Decrypt(urlParam) : urlParam;
                    parameters.ControlId = Guid.Parse(parameter);
                }
                else if (key.EqualsIgnoreCase(UriParameters.ProcessingMode))
                {
                    string parameter = isEncrypted ? SecurityUtil.Decrypt(urlParam) : urlParam;
                    parameters.ProcessingMode = (ProcessingMode)Enum.Parse(typeof(ProcessingMode), parameter);
                }
                else if (key.EqualsIgnoreCase(UriParameters.ReportServerUrl))
                {
                    parameters.ReportServerUrl = isEncrypted ? SecurityUtil.Decrypt(urlParam) : urlParam;
                }
                else if (key.EqualsIgnoreCase(UriParameters.Username))
                {
                    parameters.Username = isEncrypted ? SecurityUtil.Decrypt(urlParam) : urlParam;
                }
                else if (key.EqualsIgnoreCase(UriParameters.Password))
                {
                    parameters.Password = isEncrypted ? SecurityUtil.Decrypt(urlParam) : urlParam;
                }
                else if (key.EqualsIgnoreCase(UriParameters.EventsHandlerType))
                {
                    parameters.EventsHandlerType = isEncrypted ? SecurityUtil.Decrypt(urlParam) : urlParam;
                }
                else if (key.EqualsIgnoreCase(UriParameters.DataSourceCredentials))
                {
                    string json = isEncrypted ? SecurityUtil.Decrypt(urlParam) : urlParam;
                    parameters.DataSourceCredentials = JsonConvert.DeserializeObject<DataSourceCredentials[]>(json);
                }
                else if (!settinsManager.IsControlSetting(key))
                {
                    string[] values = queryString.GetValues(key);
                    if (values != null)
                    {
                        foreach (string value in values)
                        {
                            string realValue = isEncrypted ? SecurityUtil.Decrypt(value) : value;
                            Tuple<string, bool> parsedKey = ParseKey(key);
                            string realKey = parsedKey.Item1;
                            bool isVisible = parsedKey.Item2;

                            if (parameters.ReportParameters.ContainsKey(realKey))
                            {
                                parameters.ReportParameters[realKey].Values.Add(realValue);
                            }
                            else
                            {
                                ReportParameter reportParameter = new ReportParameter(realKey) {Visible = isVisible};
                                reportParameter.Values.Add(realValue);
                                parameters.ReportParameters.Add(realKey, reportParameter);
                            }
                        }
                    }
                }
            }

            if (parameters.ProcessingMode == ProcessingMode.Remote 
                && string.IsNullOrEmpty(parameters.ReportServerUrl))
            {
                throw new MvcReportViewerException("Report Server is not specified.");
            }

            if (string.IsNullOrEmpty(parameters.ReportPath))
            {
                throw new MvcReportViewerException("Report is not specified.");
            }

            return parameters;
        }

        private static Tuple<string, bool> ParseKey(string key)
        {
            if (!key.Contains(MvcReportViewerIframe.VisibilitySeparator))
            {
                return new Tuple<string, bool>(key, true);
            }

            string[] parts = key.Split(new[] { MvcReportViewerIframe.VisibilitySeparator }, StringSplitOptions.RemoveEmptyEntries);
            bool isVisible;
            if (parts.Length != 2 || !bool.TryParse(parts[1], out isVisible))
            {
                return new Tuple<string, bool>(key, true);
            }

            return new Tuple<string, bool>(parts[0], isVisible);
        }

        private static bool CheckEncryption(ref NameValueCollection source)
        {
            bool isEncrypted = Config.EncryptParameters;

            // each parameter is encrypted when POST method is used
            if (string.Compare(HttpContext.Current.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase) == 0)
            {
                return isEncrypted;
            }

            if (!isEncrypted)
            {
                return false;
            }

            string encrypted = source[UriParameters.Encrypted];
            string decrypted = SecurityUtil.Decrypt(encrypted);
            source = HttpUtility.ParseQueryString(decrypted);
            return false;                                       // Return false here because we have already decrypted query string
        }

        private static void ResetDefaultCredentials(NameValueCollection queryString, ReportViewerParameters parameters)
        {
            if (queryString.ContainsKeyIgnoreCase(UriParameters.Username) ||
                queryString.ContainsKeyIgnoreCase(UriParameters.Password))
            {
                parameters.Username = string.Empty;
                parameters.Password = string.Empty;
            }
        }

        private ReportViewerParameters InitializeDefaults()
        {
            ReportViewerParameters parameters = new ReportViewerParameters
                {
                    ReportServerUrl = Config.ReportServerUrl,
                    Username = Config.Username,
                    Password = Config.Password,
                    IsAzureSsrs = Config.IsAzureSSRS
                };

            return parameters;
        }
    }
}
