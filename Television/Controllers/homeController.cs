using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Web;
using System.Web.Mvc;

namespace Annytab.Television.Controllers
{
    /// <summary>
    /// This class controls the front pages of the website
    /// </summary>
    public class homeController : Controller
    {
        #region View methods
        
        // Get the default page
        // GET: /home/
        [HttpGet]
        public ActionResult index()
        {
            // Get the current domain and the home page
            Domain currentDomain = Tools.GetCurrentDomain();
            StaticPage staticPage = StaticPage.GetOneByConnectionId(1, currentDomain.front_end_language);
            staticPage = staticPage != null ? staticPage : new StaticPage();

            // Set form values
            ViewBag.BreadCrumbs = new List<BreadCrumb>(0);
            ViewBag.TranslatedTexts = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.StaticPage = staticPage;
            ViewBag.UserSettings = (Dictionary<string, string>)Session["UserSettings"];
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Return the view
            return View();

        } // End of the index method

        // Get the search result page
        // GET: /home/search/
        [HttpGet]
        public ActionResult search()
        {
            // Get the current domain and the home page
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(2);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("search_result"), "/home/search"));

            // Set form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.UserSettings = (Dictionary<string, string>)Session["UserSettings"];
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Return the view
            return View();

        } // End of the search method

        // Get the channel page
        // GET: /home/channel/
        [HttpGet]
        public ActionResult channel(string id = "", string password = "")
        {
            // Get the domain and the channel
            Domain currentDomain = Tools.GetCurrentDomain();
            Channel post = Channel.GetOneByPageName(id, currentDomain.front_end_language);
            
            // Make sure that the post not is null
            if (post == null)
            {
                Response.StatusCode = 404;
                Response.Status = "404 Not Found";
                Response.Write(Tools.GetHttpNotFoundPage());
                return new EmptyResult();
            }

            // Check if the channel is password protected
            if(post.password != password)
            {
                return RedirectToAction("protected_channel", "home", new { id = id });
            }

            // Get additional data
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");
            Administrator sender = Administrator.GetOneById(post.administrator_id, currentDomain.front_end_language);

            // Make sure that the sender not is null
            if (sender == null)
            {
                sender = new Administrator();
                sender.public_name = " - ";
            }

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(2);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(post.title, "/home/channel/" + post.page_name));

            // Update page views
            if (post.page_views <= Int32.MaxValue - 1)
            {
                Channel.UpdatePageviews(post.id, post.page_views + 1);
            }

            // Set form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.Channel = post;
            ViewBag.Sender = sender;
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Return the view
            return View();

        } // End of the channel method

        // Get login page for a protected channel
        // GET: /home/protected_channel/test
        [HttpGet]
        public ActionResult protected_channel(string id = "")
        {
            // Get the domain and the channel
            Domain currentDomain = Tools.GetCurrentDomain();
            Channel post = Channel.GetOneByPageName(id, currentDomain.front_end_language);

            // Make sure that the post not is null
            if (post == null)
            {
                Response.StatusCode = 404;
                Response.Status = "404 Not Found";
                Response.Write(Tools.GetHttpNotFoundPage());
                return new EmptyResult();
            }

            // Get additional data
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(2);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(post.title, "/home/protected_channel/" + post.page_name));

            // Set form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.Channel = post;
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Return the view
            return View();

        } // End of the protected_channel method


        // Get an information page
        // GET: /home/page/
        [HttpGet]
        public ActionResult page(string id = "")
        {
            // Get the current domain and the static page
            Domain currentDomain = Tools.GetCurrentDomain();
            StaticPage staticPage = StaticPage.GetOneByPageName(id, currentDomain.front_end_language);

            // Make sure that the static page not is null
            if(staticPage == null)
            {
                Response.StatusCode = 404;
                Response.Status = "404 Not Found";
                Response.Write(Tools.GetHttpNotFoundPage());
                return new EmptyResult();
            }

            // Get translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(2);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(staticPage.link_name, "/home/page/" + staticPage.page_name));

            // Set form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.StaticPage = staticPage;
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Return the view
            return View();

        } // End of the page method

        // Get user information
        // GET: /home/user/1
        [HttpGet]
        public ActionResult user(Int32 id = 0)
        {
            // Get the current domain and the author
            Domain currentDomain = Tools.GetCurrentDomain();
            Administrator user = Administrator.GetOneById(id, currentDomain.front_end_language);

            // Make sure that the user not is null
            if (user == null)
            {
                Response.StatusCode = 404;
                Response.Status = "404 Not Found";
                Response.Write(Tools.GetHttpNotFoundPage());
                return new EmptyResult();
            }

            // Get translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(2);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(user.public_name, "/home/user/" + id.ToString()));

            // Set form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.User = user;
            ViewBag.UserSettings = (Dictionary<string, string>)Session["UserSettings"];
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Return the view
            return View();

        } // End of the user method

        // Get the error page
        // GET: /home/error/
        [HttpGet]
        public ActionResult error(string id = "")
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Set the connection id
            byte connectionId = 2;
            if (id == "invalid-input")
            {
                connectionId = 3;
            }
            else if (id == "404")
            {
                connectionId = 4;
            }            
            else
            {
                id = "general";
            }
               
            // Get the error page
            StaticPage staticPage = StaticPage.GetOneByConnectionId(connectionId, currentDomain.front_end_language);
            staticPage = staticPage != null ? staticPage : new StaticPage();

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(2);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(staticPage.link_name, "/home/error/" + id.ToString()));

            // Set form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.StaticPage = staticPage;
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Return the view
            return View();

        } // End of the error method

        #endregion

        #region Post methods

        // Search for posts
        // POST: /home/search
        [HttpPost]
        public ActionResult search(FormCollection collection)
        {
            // Get the keywords
            string keywordString = collection["txtSearch"];

            // Return the url with search parameters
            return Redirect("/home/search?kw=" + Server.UrlEncode(keywordString));

        } // End of the search method

        // Sort channels on the index page
        // POST: /home/sort_home
        [HttpPost]
        public ActionResult sort_home(FormCollection collection)
        {
            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get the form data
            string sort_field = collection["selectSortField"] != null ? collection["selectSortField"] : "id";
            string sort_order = collection["selectSortOrder"] != null ? collection["selectSortOrder"] : "ASC";
            string page_size = collection["selectPageSize"] != null ? collection["selectPageSize"] : "10";

            // Create a new dictionary
            Dictionary<string, string> userSettings = new Dictionary<string, string>(3);
            userSettings.Add("sort_field", sort_field);
            userSettings.Add("sort_order", sort_order);
            userSettings.Add("page_size", page_size);

            // Save the dictionary to a session
            Session["UserSettings"] = userSettings;

            // Redirect the user to the start page
            return RedirectToAction("index", "home");

        } // End of the sort_home method

        // Sort the search result
        // POST: /home/sort_search
        [HttpPost]
        public ActionResult sort_search(FormCollection collection)
        {
            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get the form data
            string keywords = collection["txtFormSearchBox"] != null ? collection["txtFormSearchBox"] : "";
            string sort_field = collection["selectSortField"] != null ? collection["selectSortField"] : "id";
            string sort_order = collection["selectSortOrder"] != null ? collection["selectSortOrder"] : "ASC";
            string page_size = collection["selectPageSize"] != null ? collection["selectPageSize"] : "10";

            // Create a new dictionary
            Dictionary<string, string> userSettings = new Dictionary<string, string>(3);
            userSettings.Add("sort_field", sort_field);
            userSettings.Add("sort_order", sort_order);
            userSettings.Add("page_size", page_size);

            // Save the dictionary to a session
            Session["UserSettings"] = userSettings;
            
            // Redirect the user to the category page
            return RedirectToAction("search", "home", new { kw = Server.UrlEncode(keywords) });

        } // End of the sort_search method

        // Sort the the list of channels by a user
        // POST: /home/sort_user
        [HttpPost]
        public ActionResult sort_user(FormCollection collection)
        {
            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get the form data
            Int32 user_id = 0;
            Int32.TryParse(collection["hiddenUserId"], out user_id);
            string sort_field = collection["selectSortField"] != null ? collection["selectSortField"] : "id";
            string sort_order = collection["selectSortOrder"] != null ? collection["selectSortOrder"] : "ASC";
            string page_size = collection["selectPageSize"] != null ? collection["selectPageSize"] : "10";

            // Create a new dictionary
            Dictionary<string, string> userSettings = new Dictionary<string, string>(3);
            userSettings.Add("sort_field", sort_field);
            userSettings.Add("sort_order", sort_order);
            userSettings.Add("page_size", page_size);

            // Save the dictionary to a session
            Session["UserSettings"] = userSettings;

            // Redirect the user to the author page
            return RedirectToAction("user", "home", new { id = user_id });

        } // End of the sort_user method

        // Enter a protected channel
        // POST: /home/protected_channel
        [HttpPost]
        public ActionResult protected_channel(FormCollection collection)
        {
            // Get the password
            string pagename = collection["hiddenChannelName"];
            string password = collection["txtPassword"];

            // Redirect the user to the channel
            return RedirectToAction("channel", "home", new { id = pagename, password = password });

        } // End of the protected_channel method

        #endregion

    } // End of the class

} // End of the namespace