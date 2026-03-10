using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using System.Text;
using System.IO;
using System.IO.Compression;

/// <summary>
/// This class is used to handle sitemaps
/// </summary>
public static class SitemapManager
{
    /// <summary>
    /// Create the sitemap for a domain
    /// </summary>
    /// <param name="domain">A reference to the domain</param>
    /// <param name="priorityPages">The priority for static pages</param>
    /// <param name="priorityChannels">The priority for channels</param>
    /// <param name="changeFrequency">The change frequency</param>
    public static void CreateSitemap(Domain domain, string priorityPages, string priorityChannels, string changeFrequency)
    {
        // Create the directory path
        string directoryPath = HttpContext.Current.Server.MapPath("/Content/domains/" + domain.id.ToString() + "/sitemaps/");

        // Check if the directory exists
        if (System.IO.Directory.Exists(directoryPath) == false)
        {
            // Create the directory
            System.IO.Directory.CreateDirectory(directoryPath);
        }

        // Create the file
        string filepath = directoryPath + "Sitemap.xml.gz";

        // Get static pages and channels
        List<StaticPage> staticPages = StaticPage.GetAllActiveLinks(domain.front_end_language, "id", "ASC");
        List<Channel> channels = Channel.GetAll(domain.front_end_language, "id", "ASC");

        // Create variables
        GZipStream gzipStream = null;
        XmlTextWriter xmlTextWriter = null;

        try
        {
            // Create a gzip stream
            gzipStream = new GZipStream(new FileStream(filepath, FileMode.Create), CompressionMode.Compress);

            // Create a xml text writer
            xmlTextWriter = new XmlTextWriter(gzipStream, new UTF8Encoding(true));

            // Write the start of the document
            xmlTextWriter.WriteStartDocument();

            // Write the url set for the xml document <urlset>
            xmlTextWriter.WriteStartElement("urlset");
            xmlTextWriter.WriteAttributeString("xmlns", "http://www.sitemaps.org/schemas/sitemap/0.9");
            xmlTextWriter.WriteAttributeString("xmlns:image", "http://www.google.com/schemas/sitemap-image/1.1");
            xmlTextWriter.WriteAttributeString("xmlns:video", "http://www.google.com/schemas/sitemap-video/1.1");

            // Create the start string
            string baseUrl = domain.web_address;

            // Add the baseurl
            CreateUrlPost(xmlTextWriter, baseUrl, "1.0", changeFrequency, DateTime.UtcNow);

            // Loop static pages
            for (int i = 0; i < staticPages.Count; i++)
            {
                // Create the url post
                CreateUrlPost(xmlTextWriter, baseUrl + "/home/page/" + staticPages[i].page_name, priorityPages, changeFrequency, DateTime.UtcNow);
            }

            // Loop channels
            for (int i = 0; i < channels.Count; i++)
            {
                // Create the url post
                CreateUrlPost(xmlTextWriter, baseUrl + "/home/channel/" + channels[i].page_name, priorityChannels, changeFrequency, DateTime.UtcNow);
            }

            // Write the end tag for the xml document </urlset>
            xmlTextWriter.WriteEndDocument();
        }
        catch (Exception e)
        {
            throw e;
        }
        finally
        {
            // Close streams
            if (xmlTextWriter != null)
            {
                // Close the XmlTextWriter
                xmlTextWriter.Close();
            }
            if (gzipStream != null)
            {
                // Close the gzip stream
                gzipStream.Close();
            }
        }

    } // End of the CreateSitemap method

    /// <summary>
    /// Create a url post
    /// </summary>
    /// <param name="xmlTextWriter">A reference to a XmlTextWriter</param>
    /// <param name="url">The url as a string</param>
    /// <param name="priority">The priority as a string</param>
    /// <param name="changeFrequency">The change frequency</param>
    /// <param name="lastModifiedDate">The date for the last modification</param>
    private static void CreateUrlPost(XmlTextWriter xmlTextWriter, string url, string priority, string changeFrequency, DateTime lastModifiedDate)
    {
        xmlTextWriter.WriteStartElement("url");
        xmlTextWriter.WriteStartElement("loc");
        xmlTextWriter.WriteString(url);
        xmlTextWriter.WriteEndElement();
        xmlTextWriter.WriteStartElement("lastmod");
        xmlTextWriter.WriteString(string.Format("{0:yyyy-MM-dd}", lastModifiedDate));
        xmlTextWriter.WriteEndElement();
        xmlTextWriter.WriteStartElement("changefreq");
        xmlTextWriter.WriteString(changeFrequency);
        xmlTextWriter.WriteEndElement();
        xmlTextWriter.WriteStartElement("priority");
        xmlTextWriter.WriteString(priority);
        xmlTextWriter.WriteEndElement();
        xmlTextWriter.WriteEndElement();

    } // End of the CreateUrlPost method

} // End of the class