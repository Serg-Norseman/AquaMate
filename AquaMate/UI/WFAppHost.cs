/*
 *  AquaMate, home aquariums manager.
 *  Copyright (C) 2019-2026 by Sergey V. Zhdanovskih.
 *  
 *  Licensed under the GNU General Public License (GPL) v3.
 *  See LICENSE file in the project root for full license information.
 */

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using AquaMate.Core;
using AquaMate.MCP;
using AquaMate.UI.Components;
using AquaMate.UI.Dialogs;
using ZLMKit.MCP;

namespace AquaMate.UI
{
    /// <summary>
    /// 
    /// </summary>
    public class WFAppHost : AppHost
    {
        public WFAppHost() : base()
        {
            Application.ApplicationExit += Application_ApplicationExit;
        }

        private void Application_ApplicationExit(object sender, EventArgs e)
        {
            mcpShutdown();
        }

        protected override void AppInit()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            RegisterViews();

            mcpStartup();
        }

        protected override void AppRun(AquaMate.UI.IView view)
        {
            var mainForm = view as Form;
            Application.Run(mainForm);
        }

        public override byte[] ImageToByte(Image image)
        {
            return (image == null) ? null : UIHelper.ImageToByte(image, ImageFormat.Jpeg);
        }

        public override Image ByteToImage(byte[] imageBytes)
        {
            return (imageBytes == null) ? null : UIHelper.ByteToImage(imageBytes);
        }

        public override Image LoadImage()
        {
            Image image = null;

            string fileName = UIHelper.GetOpenFile("title", "context",
                          "Image Files (*.jpg; *.jpeg; *.png; *.gif; *.tiff)|*.jpg;*.jpeg;*.png;*.gif;*.tiff",
                          1, "");

            if (string.IsNullOrEmpty(fileName))
                return null;

            if (File.Exists(fileName)) {
                using (FileStream stream = File.Open(fileName, FileMode.Open)) {
                    BinaryReader br = new BinaryReader(stream);
                    byte[] data = br.ReadBytes((int)stream.Length);
                    image = UIHelper.ByteToImage(data);
                }
            }

            return image;
        }

        public override void SaveImage(Image image)
        {
            string fileName = UIHelper.GetSaveFile("title", "context",
                          "Image Files (*.jpg; *.jpeg; *.png; *.gif; *.tiff)|*.jpg;*.jpeg;*.png;*.gif;*.tiff",
                          1, "jpg", "", true);

            if (string.IsNullOrEmpty(fileName))
                return;

            image.Save(fileName);
        }

        public static void RegisterViews()
        {
            ViewFactory.Reset();

            ViewFactory.Register<IAquariumEditorView>(args => new AquariumEditDlg());
            ViewFactory.Register<ICalculatorView>(args => new CalculatorDlg());
            ViewFactory.Register<ISettingsDialogView>(args => new SettingsDlg());
            ViewFactory.Register<ITankEditorView>(args => new TankEditDlg());
        }

        #region MCP Support

        private MCPServer fMCPServer;
        private RuntimeContext fRuntimeContext;

        public RuntimeContext RuntimeContext { get => fRuntimeContext; }

        public static void mcpShowDialog()
        {
            using (var dlg = new MCPServerForm()) {
                dlg.ShowDialog();
            }
        }

        public bool mcpStartup()
        {
            try {
                RuntimeContext.Initialize();

                fMCPServer = new MCPServer();
                fRuntimeContext = new RuntimeContext(fMCPServer);
                fMCPServer.Context = fRuntimeContext;

                RuntimeContext.InitFeatures(fMCPServer);
                return true;
            } catch (Exception ex) {
                //Logger.WriteError("GKMCPPlugin.Startup()", ex);
                return false;
            }
        }

        public bool mcpShutdown()
        {
            bool result = true;
            try {
                StopAsync();
            } catch (Exception ex) {
                //Logger.WriteError("GKMCPPlugin.Shutdown()", ex);
                result = false;
            }
            return result;
        }

        internal bool IsRunning()
        {
            return fMCPServer.IsRunning;
        }

        internal async Task StartAsync()
        {
            var mcpSettings = ALSettings.Instance.MCPSettings;
            await fMCPServer.StartAsync(mcpSettings.ServerHost, mcpSettings.ServerPort, mcpSettings.EnableCors, mcpSettings.AllowedHosts, mcpSettings.VerboseLogging);
        }

        internal async Task StopAsync()
        {
            await fMCPServer.StopAsync();
        }

        public void LoadOptions()
        {
            ALSettings.Instance.LoadFromFile(Path.Combine(AppHost.GetAppDataPath(), "AquaMate.ini"));
            if (ALSettings.Instance.MCPSettings.AutoStart) {
                StartAsync();
            }
        }

        public void SaveOptions()
        {
            ALSettings.Instance.SaveToFile(Path.Combine(AppHost.GetAppDataPath(), "AquaMate.ini"));
        }

        #endregion
    }
}
