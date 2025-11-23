using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto_8
{
    public class SimpleBrowser : Form
    {
        private WebBrowser browser = new WebBrowser();
        private TextBox urlBox = new TextBox();
        private ComboBox siteSelector = new ComboBox();

        [STAThread]
        static void Main()
        {
            Application.Run(new SimpleBrowser());
        }

        public SimpleBrowser()
        {
            this.Text = "Navegador Simple - Sin Errores";
            this.Size = new Size(900, 600);

            // Selector de sitios
            siteSelector.Location = new Point(10, 10);
            siteSelector.Size = new Size(150, 25);
            siteSelector.Items.AddRange(new string[] {
                "Bing", "Wikipedia", "GitHub", "YouTube", "StackOverflow"
            });
            siteSelector.SelectedIndex = 0;
            siteSelector.SelectedIndexChanged += SiteSelector_Changed;

            // Barra de URL
            urlBox.Location = new Point(170, 10);
            urlBox.Size = new Size(500, 25);
            urlBox.Text = "https://www.bing.com";

            // Botón Ir
            Button goBtn = new Button();
            goBtn.Text = "Ir";
            goBtn.Location = new Point(675, 10);
            goBtn.Size = new Size(50, 25);
            goBtn.Click += (s, e) => Navigate();

            // Navegador (CON ERRORES DESHABILITADOS)
            browser.Location = new Point(10, 45);
            browser.Size = new Size(865, 520);
            browser.ScriptErrorsSuppressed = true; // ⭐ IMPORTANTE ⭐

            this.Controls.AddRange(new Control[] { siteSelector, urlBox, goBtn, browser });
            Navigate();
        }

        private void SiteSelector_Changed(object sender, EventArgs e)
        {
            switch (siteSelector.SelectedItem.ToString())
            {
                case "Bing": urlBox.Text = "https://www.bing.com"; break;
                case "Wikipedia": urlBox.Text = "https://es.wikipedia.org"; break;
                case "GitHub": urlBox.Text = "https://github.com"; break;
                case "YouTube": urlBox.Text = "https://www.youtube.com"; break;
                case "StackOverflow": urlBox.Text = "https://stackoverflow.com"; break;
            }
            Navigate();
        }

        private void Navigate()
        {
            browser.Navigate(urlBox.Text);
        }
    }
}