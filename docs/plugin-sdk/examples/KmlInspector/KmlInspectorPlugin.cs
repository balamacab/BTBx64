using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using GamingFer.BTB.Plugins;

namespace ExampleVendor.BTB
{
    public sealed class KmlInspectorPlugin : IPluginV1
    {
        public string Id { get { return "examplevendor.kml-inspector"; } }
        public int ApiVersion { get { return 1; } }

        public void Register(PluginContext context)
        {
            context.AddMenuItem("Tools", "Inspect KML coordinates", delegate
            {
                using (OpenFileDialog picker = new OpenFileDialog())
                {
                    picker.Filter = "KML (*.kml)|*.kml";
                    picker.CheckFileExists = true;
                    if (picker.ShowDialog(context.Owner) != DialogResult.OK) return;
                    try
                    {
                        int count = CountCoordinates(picker.FileName);
                        MessageBox.Show(context.Owner, count.ToString(CultureInfo.InvariantCulture)
                            + " valid coordinate tuples. No BTB project changes were made.",
                            "KML inspection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(context.Owner, ex.Message, "KML inspection",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            });
        }

        // Read-only demonstration; not a route importer or projection engine.
        // Bounded file size; XML DTD and external entities are prohibited.
        public static int CountCoordinates(string file)
        {
            using (FileStream stream = File.OpenRead(file))
            {
                if (stream.Length > 4 * 1024 * 1024)
                    throw new IOException("Example accepts KML files up to 4 MiB.");
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.ProhibitDtd = true;
                settings.XmlResolver = null;
                XmlDocument doc = new XmlDocument();
                doc.XmlResolver = null;
                using (XmlReader reader = XmlReader.Create(stream, settings)) doc.Load(reader);
                int count = 0;
                foreach (XmlNode node in doc.GetElementsByTagName("coordinates", "*"))
                {
                    string[] tuples = node.InnerText.Split(
                        new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string tuple in tuples)
                    {
                        string[] fields = tuple.Split(',');
                        double lon, lat, altitude;
                        if ((fields.Length != 2 && fields.Length != 3)
                            || !Finite(fields[0], out lon) || !Finite(fields[1], out lat)
                            || lon < -180 || lon > 180 || lat < -90 || lat > 90
                            || (fields.Length == 3 && !Finite(fields[2], out altitude)))
                            throw new FormatException("Invalid KML coordinate: " + tuple);
                        count++;
                    }
                }
                return count;
            }
        }

        private static bool Finite(string text, out double value)
        {
            return Double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && !Double.IsNaN(value) && !Double.IsInfinity(value);
        }
    }
}
