using System;
using System.Windows.Forms;
using GamingFer.BTB.Plugins;

namespace ExampleVendor.BTB
{
    public sealed class HelloPlugin : IPluginV1
    {
        public string Id { get { return "examplevendor.hello"; } }
        public int ApiVersion { get { return 1; } }

        public void Register(PluginContext context)
        {
            EventHandler open = delegate(object sender, EventArgs e)
            {
                using (Form dialog = new Form())
                {
                    dialog.Text = "SDK Hello";
                    dialog.StartPosition = FormStartPosition.CenterParent;
                    dialog.Width = 480;
                    dialog.Height = 160;
                    Label label = new Label();
                    label.Dock = DockStyle.Fill;
                    label.Padding = new Padding(12);
                    label.Text = "The plugin is running in the real host.\r\nBTB directory: " + context.BaseDirectory;
                    dialog.Controls.Add(label);
                    Button close = new Button();
                    close.Text = "Close";
                    close.Dock = DockStyle.Bottom;
                    close.DialogResult = DialogResult.OK;
                    dialog.Controls.Add(close);
                    dialog.AcceptButton = close;
                    dialog.ShowDialog(context.Owner);
                }
            };
            context.AddMenuItem("Tools", "SDK Hello", open);
            context.AddToolbarButton("hello", "SDK Hello", null, open);
        }
    }
}
