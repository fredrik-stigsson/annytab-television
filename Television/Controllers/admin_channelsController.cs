using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Annytab.Television.Controllers
{
    /// <summary>
    /// This class controls the administration of channels
    /// </summary>
    [ValidateInput(false)]
    public class admin_channelsController : Controller
    {
        #region View methods

        // Get the list of channels
        // GET: /admin_channels/
        [HttpGet]
        public ActionResult index()
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();
            ViewBag.CurrentDomain = currentDomain;

            // Get query paramaters
            ViewBag.QueryParams = new QueryParams(Request);

            // Check if the administrator is authorized
            if (Administrator.IsAuthorized(Administrator.GetAllAdminRoles()) == true)
            {
                ViewBag.TranslatedTexts = StaticText.GetAll(currentDomain.back_end_language, "id", "ASC");
                ViewBag.AdminSession = true;
                return View();
            }
            else
            {
                // Redirect the user to the start page
                return RedirectToAction("index", "admin_login");
            }

        } // End of the index method

        // Search in the list
        // POST: /admin_channels/search
        [HttpPost]
        public ActionResult search(FormCollection collection)
        {
            // Get the search data
            string keywordString = collection["txtSearch"];
            string sort_field = collection["selectSortField"];
            string sort_order = collection["selectSortOrder"];
            string page_size = collection["selectPageSize"];

            // Return the url with search parameters
            return Redirect("/admin_channels?kw=" + Server.UrlEncode(keywordString) + "&sf=" + sort_field + "&so=" + sort_order + "&pz=" + page_size);

        } // End of the search method

        // Get the edit form
        // GET: /admin_channels/edit/1?returnUrl=?kw=df&so=ASC
        [HttpGet]
        public ActionResult edit(Int32 id = 0, string returnUrl = "/admin_channels")
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();
            ViewBag.CurrentDomain = currentDomain;

            // Get query paramaters
            ViewBag.QueryParams = new QueryParams(returnUrl);

            // Check if the administrator is authorized
            if (Administrator.IsAuthorized(new string[] { "Administrator", "Editor" }) == true)
            {
                ViewBag.AdminSession = true;
            }
            else if (Administrator.IsAuthorized(Administrator.GetAllAdminRoles()) == true)
            {
                ViewBag.AdminSession = true;
                ViewBag.AdminErrorCode = 1;
                ViewBag.TranslatedTexts = StaticText.GetAll(currentDomain.back_end_language, "id", "ASC");
                return View("index");
            }
            else
            {
                // Redirect the user to the start page
                return RedirectToAction("index", "admin_login");
            }

            // Add data to the view
            ViewBag.Channel = Channel.GetOneById(id);
            ViewBag.TranslatedTexts = StaticText.GetAll(currentDomain.back_end_language, "id", "ASC");
            ViewBag.ReturnUrl = returnUrl;

            // Make sure that post not is null
            if (ViewBag.Channel == null)
            {
                // Create a new empty post
                ViewBag.Channel = new Channel();
            }

            // Return the edit view
            return View("edit");

        } // End of the edit method

        // Get the images form
        // GET: /admin_channels/images/1?returnUrl=?kw=df&so=ASC
        [HttpGet]
        public ActionResult images(Int32 id = 0, string returnUrl = "/admin_channels")
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();
            ViewBag.CurrentDomain = currentDomain;

            // Get query parameters
            ViewBag.QueryParams = new QueryParams(returnUrl);

            // Check if the administrator is authorized
            if (Administrator.IsAuthorized(new string[] { "Administrator", "Editor" }) == true)
            {
                ViewBag.AdminSession = true;
            }
            else if (Administrator.IsAuthorized(Administrator.GetAllAdminRoles()) == true)
            {
                ViewBag.AdminSession = true;
                ViewBag.AdminErrorCode = 1;
                ViewBag.TranslatedTexts = StaticText.GetAll(currentDomain.back_end_language, "id", "ASC");
                return View("index");
            }
            else
            {
                // Redirect the user to the start page
                return RedirectToAction("index", "admin_login");
            }

            // Add data to the form
            ViewBag.Channel = Channel.GetOneById(id);
            ViewBag.MainImageUrl = Tools.GetChannelMainImageUrl(id);
            ViewBag.TranslatedTexts = StaticText.GetAll(currentDomain.back_end_language, "id", "ASC");
            ViewBag.ReturnUrl = returnUrl;

            // Return the view
            if (ViewBag.Channel != null)
            {
                return View("images");
            }
            else
            {
                return Redirect(returnUrl);
            }

        } // End of the images method

        #endregion

        #region Post methods

        // Update the post
        // POST: /admin_channels/edit
        [HttpPost]
        public ActionResult edit(FormCollection collection)
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();
            ViewBag.CurrentDomain = currentDomain;

            // Get form values
            Int32 id = Convert.ToInt32(collection["txtId"]);
            Int32 language_id = currentDomain.back_end_language;
            Int32 administrator_id = Convert.ToInt32(collection["hiddenAdministratorId"]);
            string meta_robots = collection["selectMetaRobots"];
            string title = collection["txtTitle"];
            string main_content = collection["txtDescription"];
            string meta_description = collection["txtMetaDescription"];
            string meta_keywords = collection["txtMetaKeywords"];
            string page_name = collection["txtPageName"];
            string password = collection["txtPassword"];
            string returnUrl = collection["returnUrl"];

            // Get query parameters
            ViewBag.QueryParams = new QueryParams(returnUrl);

            // Check if the administrator is authorized
            if (Administrator.IsAuthorized(new string[] { "Administrator", "Editor" }) == true)
            {
                ViewBag.AdminSession = true;
            }
            else if (Administrator.IsAuthorized(Administrator.GetAllAdminRoles()) == true)
            {
                ViewBag.AdminSession = true;
                ViewBag.AdminErrorCode = 1;
                ViewBag.TranslatedTexts = StaticText.GetAll(currentDomain.back_end_language, "id", "ASC");
                return View("index");
            }
            else
            {
                // Redirect the user to the start page
                return RedirectToAction("index", "admin_login");
            }

            // Get translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.back_end_language, "id", "ASC");

            // Get the post
            Channel post = Channel.GetOneById(id);

            // Check if the post exists
            if (post == null)
            {
                // Create a new post
                post = new Channel();
            }

            // Set values for the post
            post.language_id = language_id;
            post.administrator_id = administrator_id;
            post.meta_robots = meta_robots;
            post.title = title;
            post.main_content = main_content;
            post.meta_description = meta_description;
            post.meta_keywords = meta_keywords;
            post.page_name = page_name;
            post.date_updated = DateTime.UtcNow;
            post.password = password;

            // Create a error message
            string errorMessage = "";

            // Get a post on page name
            Channel postOnPageName = Channel.GetOneByPageName(post.page_name, currentDomain.back_end_language);

            // Check for errors
            if (postOnPageName != null && post.id != postOnPageName.id)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_language_unique"), tt.Get("page_name")) + "<br/>";
            }
            if (post.page_name == string.Empty)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_required"), tt.Get("page_name")) + "<br/>";
            }
            if (AnnytabDataValidation.CheckPageNameCharacters(post.page_name) == false)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_bad_chars"), tt.Get("page_name")) + "<br/>";
            }
            if (post.page_name.Length > 100)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("page_name"), "100") + "<br/>";
            }
            if (post.title.Length > 200)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("title"), "200") + "<br/>";
            }
            if (post.meta_description.Length > 200)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("meta_description"), "200") + "<br/>";
            }
            if (post.meta_keywords.Length > 200)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("keywords"), "200") + "<br/>";
            }
            if (post.password.Length > 50)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("keywords"), "50") + "<br/>";
            }

            // Check if there is errors
            if (errorMessage == "")
            {
                // Check if we should add or update the post
                if (post.id != 0)
                {
                    // Update the post
                    Channel.Update(post);
                }
                else
                {
                    // Add the post
                    Channel.Add(post);
                }

                // Redirect the user to the list
                return Redirect(returnUrl);
            }
            else
            {
                // Set form values
                ViewBag.ErrorMessage = errorMessage;
                ViewBag.Channel = post;
                ViewBag.TranslatedTexts = tt;
                ViewBag.ReturnUrl = returnUrl;

                // Return the edit view
                return View("edit");
            }

        } // End of the edit method

        // Update images for the channel
        // POST: /admin_channels/images
        [HttpPost]
        public ActionResult images(FormCollection collection)
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();
            ViewBag.CurrentDomain = currentDomain;

            // Get query parameters
            string returnUrl = collection["returnUrl"];
            ViewBag.QueryParams = new QueryParams(returnUrl);

            // Check if the administrator is authorized
            if (Administrator.IsAuthorized(new string[] { "Administrator", "Editor" }) == true)
            {
                ViewBag.AdminSession = true;
            }
            else if (Administrator.IsAuthorized(Administrator.GetAllAdminRoles()) == true)
            {
                ViewBag.AdminSession = true;
                ViewBag.AdminErrorCode = 1;
                ViewBag.TranslatedTexts = StaticText.GetAll(currentDomain.back_end_language, "id", "ASC");
                return View("index");
            }
            else
            {
                // Redirect the user to the start page
                return RedirectToAction("index", "admin_login");
            }

            // Get form values
            Int32 channel_id = Convert.ToInt32(collection["txtId"]);
            HttpPostedFileBase mainImage = Request.Files["uploadMainImage"];

            // Update images
            UpdateImages(channel_id, mainImage);

            // Redirect the user to the list
            return Redirect(returnUrl);

        } // End of the images method

        // Delete the post
        // POST: /admin_channels/delete/1?returnUrl=?kw=df&so=ASC
        [HttpGet]
        public ActionResult delete(Int32 id = 0, string returnUrl = "/admin_channels")
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();
            ViewBag.CurrentDomain = currentDomain;

            // Get query paramaters
            ViewBag.QueryParams = new QueryParams(returnUrl);

            // Check if the administrator is authorized
            if (Administrator.IsAuthorized(new string[] { "Administrator" }) == true)
            {
                ViewBag.AdminSession = true;
            }
            else if (Administrator.IsAuthorized(Administrator.GetAllAdminRoles()) == true)
            {
                ViewBag.AdminSession = true;
                ViewBag.AdminErrorCode = 1;
                ViewBag.TranslatedTexts = StaticText.GetAll(currentDomain.back_end_language, "id", "ASC");
                return View("index");
            }
            else
            {
                // Redirect the user to the start page
                return RedirectToAction("index", "admin_login");
            }

            // Create an error code variable
            Int32 errorCode = 0;

            // Delete the post and all the posts connected to this post (CASCADE)
            errorCode = Channel.DeleteOnId(id);

            // Check if there is an error
            if (errorCode != 0)
            {
                ViewBag.AdminErrorCode = errorCode;
                ViewBag.TranslatedTexts = StaticText.GetAll(currentDomain.back_end_language, "id", "ASC");
                return View("index");
            }

            // Delete all files
            DeleteAllFiles(id);

            // Redirect the user to the list
            return Redirect(returnUrl);

        } // End of the delete method

        #endregion

        #region Helper methods

        /// <summary>
        /// Update images
        /// </summary>
        /// <param name="id">The id of a channel</param>
        /// <param name="mainImage">The posted main image file</param>
        private void UpdateImages(Int32 id, HttpPostedFileBase mainImage)
        {
            // Create directory strings
            string directoryUrl = Server.MapPath("/Content/channels/" + (id / 100).ToString() + "/" + id.ToString() + "/");
            string mainImageUrl = directoryUrl + "main_image.jpg";

            // Check if the directory exists
            if (System.IO.Directory.Exists(directoryUrl) == false)
            {
                // Create the directory
                System.IO.Directory.CreateDirectory(directoryUrl);
            }

            // Save the main image
            if (mainImage != null)
            {
                mainImage.SaveAs(mainImageUrl);
            }

        } // End of the UpdateImages method

        /// <summary>
        /// Delete all the files for the channel
        /// </summary>
        /// <param name="id">The id of a channel</param>
        private void DeleteAllFiles(Int32 id)
        {
            // Define the directory url
            string directory = Server.MapPath("/Content/channels/" + (id / 100).ToString() + "/" + id.ToString());

            // Delete the directory if it exists
            if (System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.Delete(directory, true);
            }

        } // End of the DeleteAllFiles method

        #endregion

    } // End of the class

} // End of the namespace