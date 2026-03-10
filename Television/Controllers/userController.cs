using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Globalization;
using System.Threading.Tasks;

namespace Annytab.Television.Controllers
{
    /// <summary>
    /// This class controls user interaction
    /// </summary>
    public class userController : Controller
    {
        #region View methods

        // Get the user start page (my pages)
        // GET: /user/
        [HttpGet]
        public ActionResult index()
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get the signed-in administrator
            Administrator user = Administrator.GetSignedInAdministrator(currentDomain.front_end_language);

            // Check if the user is signed in
            if (user == null)
            {
                user = Administrator.GetSignedInAdministrator();
                if(user == null)
                {
                    return RedirectToAction("login", "user");
                } 
            }

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(2);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));

            // Shared form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Specific form values
            ViewBag.User = user;
            ViewBag.UserSettings = (Dictionary<string, string>)Session["UserSettings"];

            // Return the view
            return View();

        } // End of the index method

        // Get the user login page
        // GET: /user/login
        [HttpGet]
        public ActionResult login()
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("log_in"), "/user/login"));

            // Shared form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Specific form values
            ViewBag.User = new Administrator();
            
            // Return the view
            return View();

        } // End of the login method

        // Redirect the user to the facebook login
        // GET: /user/facebook_login
        [HttpGet]
        public ActionResult facebook_login()
        {
            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Create a random state
            string state = Tools.GeneratePassword();
            Session["FacebookState"] = state;

            // Create the url
            string url = "https://www.facebook.com/dialog/oauth?client_id=" + domain.facebook_app_id + "&state=" + state
                + "&response_type=code&redirect_uri=" + Server.UrlEncode(domain.web_address + "/user/facebook_login_callback");

            // Redirect the user
            return Redirect(url);

        } // End of the facebook_login method

        // Login the user with facebook
        // GET: /user/facebook_login_callback
        [HttpGet]
        public async Task<ActionResult> facebook_login_callback()
        {
            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get the state
            string state = "";
            if (Request.Params["state"] != null)
            {
                state = Server.UrlDecode(Request.Params["state"]);
            }

            // Get the state stored in the session
            string sessionState = "";
            if (Session["FacebookState"] != null)
            {
                sessionState = Session["FacebookState"].ToString();
            }

            // Get the code
            string code = "";
            if (Request.Params["code"] != null)
            {
                code = Server.UrlDecode(Request.Params["code"]);
            }

            // Make sure that the callback is valid
            if (state != sessionState || code == "")
            {
                return Redirect("/");
            }

            // Get website settings
            KeyStringList websiteSettings = WebsiteSetting.GetAllFromCache();
            string redirectHttps = websiteSettings.Get("REDIRECT-HTTPS");

            // Get the access token
            string access_token = await AnnytabExternalLogin.GetFacebookAccessToken(domain, code);

            // Get the facebook user
            Dictionary<string, object> facebookUser = await AnnytabExternalLogin.GetFacebookUser(domain, access_token);
                
            // Get the facebook data
            string facebookId = facebookUser.ContainsKey("id") == true ? facebookUser["id"].ToString() : "";
            string facebookName = facebookUser.ContainsKey("name") == true ? facebookUser["name"].ToString() : "";
            string facebookEmail = facebookId + "_facebook";

            // Get the signed in user
            Administrator user = Administrator.GetSignedInAdministrator();

            // Check if the user exists or not
            if (facebookId != "" && user != null)
            {
                // Update the user
                user.facebook_user_id = facebookId;
                Administrator.UpdateMasterPost(user);

                // Redirect the customer to his start page
                return RedirectToAction("index", "user");
            }
            else if (facebookId != "" && user == null)
            {
                // Check if we can find a user with the facebook id
                user = Administrator.GetOneByFacebookUserId(facebookId);

                // Check if the user exists
                if (user == null)
                {
                    // Create a new administrator
                    user = new Administrator();
                    user.admin_user_name = facebookEmail;
                    user.admin_password = PasswordHash.CreateHash(Tools.GeneratePassword());
                    user.admin_role = "User";
                    user.public_name = "-";
                    user.facebook_user_id = facebookId;

                    // Add the new Administrator
                    Int64 insertId = Administrator.AddMasterPost(user);
                    user.id = Convert.ToInt32(insertId);
                    Administrator.AddLanguagePost(user, domain.front_end_language);
                    Administrator.UpdatePassword(user.id, PasswordHash.CreateHash(user.admin_password));

                    // Create the administrator cookie
                    HttpCookie adminCookie = new HttpCookie("Administrator");
                    adminCookie.Value = Tools.ProtectCookieValue(user.id.ToString(), "Administration");
                    adminCookie.HttpOnly = true;
                    adminCookie.Secure = redirectHttps.ToLower() == "true" ? true : false;
                    adminCookie.Expires = DateTime.UtcNow.AddDays(100);
                    Response.Cookies.Add(adminCookie);

                    // Redirect the user to the edit user page
                    return Redirect("/user/edit");
                }
                else
                {
                    // Create the administrator cookie
                    HttpCookie adminCookie = new HttpCookie("Administrator");
                    adminCookie.Value = Tools.ProtectCookieValue(user.id.ToString(), "Administration");
                    adminCookie.Expires = DateTime.UtcNow.AddDays(100);
                    adminCookie.HttpOnly = true;
                    adminCookie.Secure = redirectHttps.ToLower() == "true" ? true : false;
                    Response.Cookies.Add(adminCookie);

                    // Redirect the user to the start page
                    return RedirectToAction("index");
                }
            }
            else
            {
                // Redirect the user to the login
                return RedirectToAction("login", "user");
            }

        } // End of the facebook_login_callback method

        // Redirect the user to the google login
        // GET: /user/google_login
        [HttpGet]
        public ActionResult google_login()
        {
            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Create a random state
            string state = Tools.GeneratePassword();
            Session["GoogleState"] = state;

            // Create the url
            string url = "https://accounts.google.com/o/oauth2/auth?scope=https%3A%2F%2Fwww.googleapis.com%2Fauth%2Fplus.me&state=" + state
                + "&redirect_uri=" + Server.UrlEncode(domain.web_address + "/user/google_login_callback") + "&response_type=code&client_id=" + domain.google_app_id
                + "&access_type=offline";

            // Redirect the customer
            return Redirect(url);

        } // End of the google_login method

        // Handle the google login callback
        // GET: /user/google_login_callback
        [HttpGet]
        public async Task<ActionResult> google_login_callback()
        {
            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get the state
            string state = "";
            if (Request.Params["state"] != null)
            {
                state = Server.UrlDecode(Request.Params["state"]);
            }

            // Get the state stored in the session
            string sessionState = "";
            if(Session["GoogleState"] != null)
            {
                sessionState = Session["GoogleState"].ToString();
            }

            // Get the code
            string code = "";
            if (Request.Params["code"] != null)
            {
                code = Server.UrlDecode(Request.Params["code"]);
            }

             // Check if this is a valid callback
            if (state != sessionState || code == "")
            {
                // Redirect the customer
                return Redirect("/");
            }

            // Get website settings
            KeyStringList websiteSettings = WebsiteSetting.GetAllFromCache();
            string redirectHttps = websiteSettings.Get("REDIRECT-HTTPS");

            // Get the access token
            string access_token = await AnnytabExternalLogin.GetGoogleAccessToken(domain, code);

            // Get the google user
            Dictionary<string, object> googleUser = await AnnytabExternalLogin.GetGoogleUser(domain, access_token);

            // Get the google data
            string googleId = googleUser.ContainsKey("id") == true ? googleUser["id"].ToString() : "";
            string googleName = googleUser.ContainsKey("displayName") == true ? googleUser["displayName"].ToString() : "";

            // Get the signed in user
            Administrator user = Administrator.GetSignedInAdministrator();

            // Check if the user exists or not
            if (googleId != "" && user != null)
            {
                // Update the user
                user.google_user_id = googleId;
                Administrator.UpdateMasterPost(user);

                // Redirect the user to his start page
                return RedirectToAction("index", "user");
            }
            else if (googleId != "" && user == null)
            {
                // Check if we can find a user with the google id
                user = Administrator.GetOneByGoogleUserId(googleId);

                // Check if the user exists
                if (user == null)
                {
                    // Create a new administrator
                    user = new Administrator();
                    user.admin_user_name = googleId + "_google";
                    user.admin_password = PasswordHash.CreateHash(Tools.GeneratePassword());
                    user.admin_role = "User";
                    user.public_name = "-";
                    user.google_user_id = googleId;

                    // Add the new Administrator
                    Int64 insertId = Administrator.AddMasterPost(user);
                    user.id = Convert.ToInt32(insertId);
                    Administrator.AddLanguagePost(user, domain.front_end_language);
                    Administrator.UpdatePassword(user.id, PasswordHash.CreateHash(user.admin_password));

                    // Create the administrator cookie
                    HttpCookie adminCookie = new HttpCookie("Administrator");
                    adminCookie.Value = Tools.ProtectCookieValue(user.id.ToString(), "Administration");
                    adminCookie.Expires = DateTime.UtcNow.AddDays(100);
                    adminCookie.HttpOnly = true;
                    adminCookie.Secure = redirectHttps.ToLower() == "true" ? true : false;
                    Response.Cookies.Add(adminCookie);

                    // Redirect the user to the edit user page
                    return Redirect("/user/edit");
                }
                else
                {
                    // Create the administrator cookie
                    HttpCookie adminCookie = new HttpCookie("Administrator");
                    adminCookie.Value = Tools.ProtectCookieValue(user.id.ToString(), "Administration");
                    adminCookie.Expires = DateTime.UtcNow.AddDays(100);
                    adminCookie.HttpOnly = true;
                    adminCookie.Secure = redirectHttps.ToLower() == "true" ? true : false;
                    Response.Cookies.Add(adminCookie);

                    // Redirect the user to the start page
                    return RedirectToAction("index");
                }
            }
            else
            {
                // Redirect the user to the login
                return RedirectToAction("login", "user");
            }

        } // End of the google_login_callback method

        // Get the user forgot password page
        // GET: /user/forgot_password
        [HttpGet]
        public ActionResult forgot_password()
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("forgot") + " " + tt.Get("password"), "/user/forgot_password"));

            // Shared values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Specific form values
            ViewBag.User = new Administrator();

            // Return the view
            return View();

        } // End of the forgot_password method

        // Get the edit form
        // GET: /user/edit
        [HttpGet]
        public ActionResult edit()
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Create the user
            Administrator user = Administrator.GetSignedInAdministrator(currentDomain.front_end_language);

            // Check if the user exists but not are translated
            if(user == null)
            {
                user = Administrator.GetSignedInAdministrator();
            }

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("edit") + " " + tt.Get("user_details").ToLower(), "/user/edit"));

            // Shared form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.TranslatedTexts = tt;
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Specific form values
            ViewBag.User = user;
            
            // Create a new empty user if the user does not exist
            if (ViewBag.User == null)
            {
                // Add data to the view
                ViewBag.User = new Administrator();
            }

            // Return the view
            return View();

        } // End of the edit method

        // Get the edit ratings form
        // GET: /user/edit_ratings
        [HttpGet]
        public ActionResult edit_ratings()
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get the signed in user
            Administrator user = Administrator.GetSignedInAdministrator();

            // Check if there is a signed in user
            if (user == null)
            {
                return RedirectToAction("login", "user");
            }

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("edit") + " " + tt.Get("ratings").ToLower(), "/user/edit_ratings"));

            // Shared form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.TranslatedTexts = tt;
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Specific form values
            ViewBag.User = user;
            
            // Return the view
            return View();

        } // End of the edit_ratings form

        #endregion

        #region Post methods

        // Update user details
        // POST: /user/edit
        [HttpPost]
        public ActionResult edit(FormCollection collection)
        {
            // Get all the form values
            Int32 id = Convert.ToInt32(collection["txtId"]);
            string user_name = collection["txtUserName"];
            string password = collection["txtPassword"];
            string email = collection["txtEmail"];
            string public_name = collection["txtPublicName"];
            string public_description = collection["txtPublicDescription"];
            HttpPostedFileBase authorImage = Request.Files["uploadMainImage"];

            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get translated texts
            KeyStringList tt = StaticText.GetAll(domain.front_end_language, "id", "ASC");

            // Get the user
            Administrator user = Administrator.GetOneById(id, domain.front_end_language);

            // Check if the user exists
            if (user == null)
            {
                // Check if the user exists but not are translated
                user = Administrator.GetOneById(id);
                if(user == null)
                {
                    // Create an empty user
                    user = new Administrator();
                }
            }

            // Convert markdown to html
            public_description = public_description.Replace(Environment.NewLine, "<br />");
            public_description = CommonMark.CommonMarkConverter.Convert(public_description, null);

            // Update values
            user.admin_user_name = user_name;
            user.email = email;
            user.public_name = public_name;
            user.public_description = public_description;

            // Create a error message
            string errorMessage = string.Empty;

            // Get the user on user name
            Administrator userOnUserName = Administrator.GetOneByUserName(user.admin_user_name);

            // Check for errors
            if (userOnUserName != null && user.id != userOnUserName.id)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_unique"), tt.Get("user_name")) + "<br/>";
            }
            if (user.admin_user_name.Length > 50)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("user_name"), "50") + "<br/>";
            }
            if (user.public_name.Length > 50)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("name"), "50") + "<br/>";
            }
            if (AnnytabDataValidation.IsEmailAddressValid(user.email) == null)
            {
                errorMessage += "&#149; " + tt.Get("error_email_valid") + "<br/>";
            }
            if (authorImage.ContentLength > 0 && Tools.IsImageJpeg(authorImage) == false)
            {
                errorMessage += "&#149; " + tt.Get("error_invalid_jpeg") + "<br/>";
            }
            if (authorImage.ContentLength > 0 && authorImage.ContentLength > 153600)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_image_size"), "150 kb") + "<br/>"; ;
            }

            // Check if there is errors
            if (errorMessage == string.Empty)
            {
                // Check if we should add or update the user
                if (user.id == 0)
                {
                    // Add the user
                    user.admin_role = "User";
                    Int64 insertId = Administrator.AddMasterPost(user);
                    user.id = Convert.ToInt32(insertId);
                    Administrator.AddLanguagePost(user, domain.front_end_language);
                    Administrator.UpdatePassword(user.id, PasswordHash.CreateHash(password));

                    // Get website settings
                    KeyStringList websiteSettings = WebsiteSetting.GetAllFromCache();
                    string redirectHttps = websiteSettings.Get("REDIRECT-HTTPS");

                    // Create the administrator cookie
                    HttpCookie adminCookie = new HttpCookie("Administrator");
                    adminCookie.Value = Tools.ProtectCookieValue(user.id.ToString(), "Administration");
                    adminCookie.Expires = DateTime.UtcNow.AddDays(100);
                    adminCookie.HttpOnly = true;
                    adminCookie.Secure = redirectHttps.ToLower() == "true" ? true : false;
                    Response.Cookies.Add(adminCookie);
                }
                else
                {
                    // Update the user
                    Administrator.UpdateMasterPost(user);

                    // Update or add the language post
                    if (Administrator.GetOneById(id, domain.front_end_language) != null)
                    {
                        Administrator.UpdateLanguagePost(user, domain.front_end_language);
                    }
                    else
                    {
                        Administrator.AddLanguagePost(user, domain.front_end_language);
                    }

                    // Only update the password if it has changed
                    if (password != "")
                    {
                        Administrator.UpdatePassword(user.id, PasswordHash.CreateHash(password));
                    }
                }

                // Update the image
                if (authorImage.ContentLength > 0)
                {
                    UpdateImage(user.id, authorImage);
                }

                // Redirect the user to the start page
                return RedirectToAction("index");
            }
            else
            {
                // Create the bread crumb list
                List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
                breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
                breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
                breadCrumbs.Add(new BreadCrumb(tt.Get("edit") + " " + tt.Get("user_details").ToLower(), "/user/edit"));

                // Shared form values
                ViewBag.BreadCrumbs = breadCrumbs;
                ViewBag.CurrentDomain = domain;
                ViewBag.CurrentLanguage = Language.GetOneById(domain.front_end_language);
                ViewBag.TranslatedTexts = tt;
                ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

                // Specific form values
                ViewBag.ErrorMessage = errorMessage;
                ViewBag.User = user;

                // Return the edit view
                return View("edit");
            }

        } // End of the edit method

        // Edit a rating
        // POST: /user/edit_rating
        [HttpPost]
        public ActionResult edit_rating(FormCollection collection)
        {
            // Make sure that the user is signed in
            Administrator user = Administrator.GetSignedInAdministrator();

            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(domain.front_end_language, "id", "ASC");

            // Check if the post request is valid
            if (user == null || collection == null)
            {
                return RedirectToAction("login", "user");
            }

            // Get the form data
            Int32 channel_id = Convert.ToInt32(collection["hiddenChannelId"]);
            decimal userVote = 0;
            decimal.TryParse(collection["userVote"], NumberStyles.Any, CultureInfo.InvariantCulture, out userVote);

            // Get the channel
            Channel channel = Channel.GetOneById(channel_id);

            // Try to get a saved rating
            ChannelRating channelRating = ChannelRating.GetOneById(channel_id, user.id);

            // Add or update the rating
            if (channelRating != null && channelRating.administrator_id == user.id)
            {
                // Update values
                channelRating.rating_date = DateTime.UtcNow;
                channelRating.rating = userVote;

                // Update the rating
                ChannelRating.Update(channelRating);
            }
            else
            {
                // Create a new rating
                channelRating = new ChannelRating();

                // Update values
                channelRating.channel_id = channel_id;
                channelRating.administrator_id = user.id;
                channelRating.rating_date = DateTime.UtcNow;
                channelRating.rating = userVote;

                // Add the rating
                ChannelRating.Add(channelRating);
            }

            // Send a email to the administrator of the website
            string subject = tt.Get("rating") + " - " + domain.website_name;
            string message = tt.Get("channel") + ": " + channelRating.channel_id.ToString() + "<br />"
                + tt.Get("user_name") + ": " + user.admin_user_name + "<br />" 
                + tt.Get("rating") + ": " + channelRating.rating.ToString();
            Tools.SendEmailToHost("", subject, message);

            // Update the rating for the channel
            Channel.UpdateRating(channelRating.channel_id);

            // Redirect the user to the channel
            return Redirect("/home/channel/" + channel.page_name);

        } // End of the edit_rating method

        // Set a rating without a redirect
        // POST: /user/set_rating
        [HttpPost]
        public ActionResult set_rating(FormCollection collection)
        {
            // Make sure that the user is signed in
            Administrator user = Administrator.GetSignedInAdministrator();

            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(domain.front_end_language, "id", "ASC");

            // Check if the post request is valid
            if (user == null || collection == null)
            {
                return RedirectToAction("login", "user");
            }

            // Get the form data
            Int32 channel_id = Convert.ToInt32(collection["hiddenChannelId"]);
            decimal userVote = 0;
            decimal.TryParse(collection["userVote"], NumberStyles.Any, CultureInfo.InvariantCulture, out userVote);

            // Try to get a saved rating
            ChannelRating channelRating = ChannelRating.GetOneById(channel_id, user.id);

            // Add or update the rating
            if (channelRating != null && channelRating.administrator_id == user.id)
            {
                // Update values
                channelRating.rating_date = DateTime.UtcNow;
                channelRating.rating = userVote;

                // Update the rating
                ChannelRating.Update(channelRating);
            }
            else
            {
                // Create a new rating
                channelRating = new ChannelRating();

                // Update values
                channelRating.channel_id = channel_id;
                channelRating.administrator_id = user.id;
                channelRating.rating_date = DateTime.UtcNow;
                channelRating.rating = userVote;

                // Add the rating
                ChannelRating.Add(channelRating);
            }

            // Send a email to the administrator of the website
            string subject = tt.Get("rating") + " - " + domain.website_name;
            string message = tt.Get("channel") + ": " + channelRating.channel_id.ToString() + "<br />"
                + tt.Get("user_name") + ": " + user.admin_user_name + "<br />"
                + tt.Get("rating") + ": " + channelRating.rating.ToString();
            Tools.SendEmailToHost("", subject, message);

            // Update the rating for the channel
            Channel.UpdateRating(channelRating.channel_id);

            // Get the channel
            Channel channel = Channel.GetOneById(channelRating.channel_id);

            // Return the current rating
            return Content(channel.rating.ToString(CultureInfo.InvariantCulture));

        } // End of the set_rating method

        // Delete a rating
        // POST: /user/delete_rating/1
        [HttpGet]
        public ActionResult delete_rating(Int32 id = 0)
        {
            // Get the signed in user
            Administrator user = Administrator.GetSignedInAdministrator();

            // Check if the post request is valid
            if (user == null)
            {
                return RedirectToAction("login", "user");
            }

            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get the rating
            ChannelRating channelRating = ChannelRating.GetOneById(id, user.id);

            // Delete the rating
            if (channelRating != null && channelRating.administrator_id == user.id)
            {
                // Delete the rating
                ChannelRating.DeleteOnId(id, user.id);

                // Update the rating for the channel
                Channel.UpdateRating(channelRating.channel_id);
            }

            // Return the edit ratings view
            return RedirectToAction("edit_ratings");

        } // End of the delete_rating method

        // Sign in the user
        // POST: /user/login
        [HttpPost]
        public ActionResult login(FormCollection collection)
        {
            // Get data from the form
            string returnUrl = collection["hiddenReturnUrl"];
            string user_name = collection["txtUserName"];
            string password = collection["txtPassword"];

            // Get the user
            Administrator user = Administrator.GetOneByUserName(user_name);

            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Check if the user exists and if the password is correct
            if (user != null && Administrator.ValidatePassword(user_name, password) == true)
            {
                // Get website settings
                KeyStringList websiteSettings = WebsiteSetting.GetAllFromCache();
                string redirectHttps = websiteSettings.Get("REDIRECT-HTTPS");

                // Create the administrator cookie
                HttpCookie adminCookie = new HttpCookie("Administrator");
                adminCookie.Value = Tools.ProtectCookieValue(user.id.ToString(), "Administration");
                adminCookie.Expires = DateTime.UtcNow.AddDays(100);
                adminCookie.HttpOnly = true;
                adminCookie.Secure = redirectHttps.ToLower() == "true" ? true : false;
                Response.Cookies.Add(adminCookie);

                // Redirect the user to the checkout page
                return Redirect(returnUrl);
            }
            else
            {
                // Create a new user
                user = new Administrator();
                user.admin_user_name = user_name;
                string error_message = "&#149; " + tt.Get("error_login");

                // Create the bread crumb list
                List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
                breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
                breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
                breadCrumbs.Add(new BreadCrumb(tt.Get("log_in"), "/user/login"));

                // Shared form values
                ViewBag.BreadCrumbs = breadCrumbs;
                ViewBag.TranslatedTexts = tt;
                ViewBag.CurrentDomain = currentDomain;
                ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
                ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

                // Specific form values
                ViewBag.User = user;
                ViewBag.ErrorMessage = error_message;
                
                // Return the login view
                return View();
            }

        } // End of the login method

        // Send an email to the user with a random password
        // GET: /user/forgot_password
        [HttpPost]
        public ActionResult forgot_password(FormCollection collection)
        {
            // Get form data
            string user_name = collection["txtUserName"];

            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get translated texts
            KeyStringList translatedTexts = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Get the user
            Administrator user = Administrator.GetOneByUserName(user_name);

            // Create a random password
            string password = Tools.GeneratePassword();
            
            // Create a error message
            string error_message = "";

            // Check if the user exists
            if(user != null)
            {
                // Create the mail message
                string subject = translatedTexts.Get("forgot") + " " + translatedTexts.Get("password");
                string message = translatedTexts.Get("user_name") + ": " + user.admin_user_name + "<br />" + translatedTexts.Get("password") + ": " + password + "<br />";

                // Try to send the email message
                if(Tools.SendEmailToUser(user.email, subject, message) == false)
                {
                    error_message += "&#149; " + translatedTexts.Get("error_send_email");
                }
            }
            else
            {
                error_message += "&#149; " + translatedTexts.Get("error_user_exists");
            }

            // Check if there is a error message
            if (error_message == "")
            {
                // Update the password
                Administrator.UpdatePassword(user.id, PasswordHash.CreateHash(password));

                // Redirect the user to the login page
                return RedirectToAction("login");
            }
            else
            {
                // Create the bread crumb list
                List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
                breadCrumbs.Add(new BreadCrumb(translatedTexts.Get("start_page"), "/"));
                breadCrumbs.Add(new BreadCrumb(translatedTexts.Get("my_pages"), "/user"));
                breadCrumbs.Add(new BreadCrumb(translatedTexts.Get("forgot") + " " + translatedTexts.Get("password"), "/user/forgot_password"));

                // Shared form values
                ViewBag.BreadCrumbs = breadCrumbs;
                ViewBag.TranslatedTexts = translatedTexts;
                ViewBag.CurrentDomain = currentDomain;
                ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
                ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

                // Specific form values
                ViewBag.User = new Administrator();
                ViewBag.ErrorMessage = error_message;
                
                // Return the view
                return View();
            }

        } // End of the forgot_password method

        // Sign out the user
        // GET: /user/logout
        [HttpGet]
        public ActionResult logout()
        {
            // Delete the administrator cookie
            HttpCookie adminCookie = new HttpCookie("Administrator");
            adminCookie.Value = "";
            adminCookie.Expires = DateTime.UtcNow.AddDays(-1);
            adminCookie.HttpOnly = true;
            Response.Cookies.Add(adminCookie);

            // Redirect the user to the login page
            return RedirectToAction("index", "home");

        } // End of the logout method

        #endregion

        #region Channels

        // Sort channels on the index page
        // POST: /user/sort_my_channels
        [HttpPost]
        public ActionResult sort_my_channels(FormCollection collection)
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
            return RedirectToAction("index", "user");

        } // End of the sort_my_channels method

        // Sort followed channels
        // POST: /user/sort_followed_channels
        [HttpPost]
        public ActionResult sort_followed_channels(FormCollection collection)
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
            return RedirectToAction("followed_channels", "user");

        } // End of the sort_followed_channels method

        // Get the edit channel form
        // GET: /user/edit_channel/2
        [HttpGet]
        public ActionResult edit_channel(Int32 id = 0)
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get the broadcaster
            Administrator user = Administrator.GetSignedInAdministrator(currentDomain.front_end_language);

            // Get the signed in administrator without language
            Administrator administrator = Administrator.GetSignedInAdministrator();

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Get the channel
            Channel channel = Channel.GetOneById(id);

            // Make sure that the request is valid
            if(administrator == null)
            {
                return RedirectToAction("login", "user");
            }
            else if(channel == null)
            {
                channel = new Channel();
            }
            else if(channel.administrator_id != administrator.id)
            {
                return RedirectToAction("index", "user");
            }

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("edit") + " " + tt.Get("channel").ToLower(), "/user/edit_channel/" + id.ToString()));

            // Shared form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.TranslatedTexts = tt;
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Specific form values
            ViewBag.User = user;
            ViewBag.Administrator = administrator;
            ViewBag.Channel = channel;

            // Return the view
            return View();

        } // End of the edit_channel method

        // Update a channel
        // POST: /user/edit_channel
        [HttpPost]
        public ActionResult edit_channel(FormCollection collection)
        {
            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get the broadcaster
            Administrator user = Administrator.GetSignedInAdministrator(domain.front_end_language);

            // Get the administrator
            Administrator administrator = Administrator.GetSignedInAdministrator();

            // Get form values
            Int32 id = Convert.ToInt32(collection["txtId"]);
            Int32 language_id = domain.front_end_language;
            Int32 administrator_id = administrator != null ? administrator.id : 0;
            string title = collection["txtTitle"];
            string main_content = collection["txtMainContent"];
            string meta_keywords = collection["txtMetaKeywords"];
            string page_name = collection["txtPagename"];
            string password = collection["txtPassword"];
            HttpPostedFileBase offlineImage = Request.Files["uploadMainImage"];

            // Get translated texts
            KeyStringList tt = StaticText.GetAll(domain.front_end_language, "id", "ASC");

            // Get the channel
            Channel channel = Channel.GetOneById(id);

            // Make sure that the request is valid
            if (administrator == null)
            {
                return RedirectToAction("login", "user");
            }
            else if (channel == null)
            {
                channel = new Channel();
                channel.date_added = DateTime.UtcNow;
            }
            else if (channel.administrator_id != administrator.id)
            {
                return RedirectToAction("index", "user");
            }

            // Convert markdown to html
            main_content = main_content.Replace(Environment.NewLine, "<br />");
            main_content = CommonMark.CommonMarkConverter.Convert(main_content, null);

            // Set the meta description
            string meta_description = StringHtmlExtensions.StripHtml(main_content);
            if(meta_description.Length > 197)
            {
                meta_description = meta_description.Substring(0, 197);
                meta_description += "...";
            }

            // Update values
            channel.language_id = language_id;
            channel.administrator_id = administrator_id;
            channel.meta_robots = "index, follow";
            channel.title = title;
            channel.main_content = main_content;
            channel.meta_description = meta_description;
            channel.meta_keywords = meta_keywords;
            channel.page_name = page_name;
            channel.date_updated = DateTime.UtcNow;
            channel.password = password;

            // Create a error message
            string errorMessage = "";

            // Get a post on page name
            Channel postOnPageName = Channel.GetOneByPageName(channel.page_name, domain.front_end_language);

            // Check for errors
            if (postOnPageName != null && channel.id != postOnPageName.id)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_language_unique"), tt.Get("page_name")) + "<br/>";
            }
            if (channel.page_name == "")
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_required"), tt.Get("page_name")) + "<br/>";
            }
            if (AnnytabDataValidation.CheckPageNameCharacters(channel.page_name) == false)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_bad_chars"), tt.Get("page_name")) + "<br/>";
            }
            if (channel.page_name.Length > 100)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("page_name"), "100") + "<br/>";
            }
            if (channel.title.Length > 200)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("title"), "200") + "<br/>";
            }
            if (channel.meta_description.Length > 200)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("meta_description"), "200") + "<br/>";
            }
            if (channel.meta_keywords.Length > 200)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("keywords"), "200") + "<br/>";
            }
            if (channel.password.Length > 50)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_field_length"), tt.Get("keywords"), "50") + "<br/>";
            }
            if (offlineImage.ContentLength > 0 && Tools.IsImageJpeg(offlineImage) == false)
            {
                errorMessage += "&#149; " + tt.Get("error_invalid_jpeg") + "<br/>";
            }
            if(offlineImage.ContentLength > 0 && offlineImage.ContentLength > 512000)
            {
                errorMessage += "&#149; " + String.Format(tt.Get("error_image_size"), "500 kb") + "<br/>"; ;
            }

            // Check if there is errors
            if (errorMessage == "")
            {
                // Check if we should add or update the post
                if (channel.id != 0)
                {
                    // Update the post
                    Channel.Update(channel);
                }
                else
                {
                    // Add the post
                    Int64 insertId = Channel.Add(channel);
                    channel.id = Convert.ToInt32(insertId);
                }

                // Update the image
                if (offlineImage.ContentLength > 0)
                {
                    UpdateVideoImage(channel.id, offlineImage);
                }

                return RedirectToAction("index", "user");
            }
            else
            {
                // Create the bread crumb list
                List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
                breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
                breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
                breadCrumbs.Add(new BreadCrumb(tt.Get("edit") + " " + tt.Get("channel").ToLower(), "/user/edit_channel/" + id.ToString()));

                // Shared form values
                ViewBag.ErrorMessage = errorMessage;
                ViewBag.BreadCrumbs = breadCrumbs;
                ViewBag.CurrentDomain = domain;
                ViewBag.CurrentLanguage = Language.GetOneById(domain.front_end_language);
                ViewBag.TranslatedTexts = tt;
                ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

                // Specific form values
                ViewBag.User = user;
                ViewBag.Administrator = administrator;
                ViewBag.Channel = channel;
                
                // Return the edit view
                return View("edit_channel");
            }

        } // End of the edit_channel method

        // Get the broadcast form
        // GET: /user/broadcast/5
        [HttpGet]
        public ActionResult broadcast(Int32 id = 0)
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get the broadcaster
            Administrator user = Administrator.GetSignedInAdministrator(currentDomain.front_end_language);

            // Get the signed in administrator without language
            Administrator administrator = Administrator.GetSignedInAdministrator();

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Get the channel
            Channel channel = Channel.GetOneById(id);

            // Make sure that the request is valid
            if (administrator == null)
            {
                return RedirectToAction("login", "user");
            }
            else if (channel == null || channel.administrator_id != administrator.id)
            {
                return RedirectToAction("index", "user");
            }

            // Update the last broadcast date
            Channel.UpdateLastBroadcastDate(channel.id);

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("broadcast"), "/user/broadcast/" + id.ToString()));

            // Shared form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.TranslatedTexts = tt;
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Specific form values
            ViewBag.User = user;
            ViewBag.Administrator = administrator;
            ViewBag.Channel = channel;
            
            // Return the view
            return View();

        } // End of the broadcast method

        // Delete a channel
        // GET: /user/delete_channel/1
        [HttpGet]
        public ActionResult delete_channel(Int32 id = 0)
        {
            // Get the current domain
            Domain domain = Tools.GetCurrentDomain();

            // Get the signed in administrator
            Administrator administrator = Administrator.GetSignedInAdministrator();

            // Get the channel
            Channel channel = Channel.GetOneById(id);

            // Make sure that the request is valid
            if (administrator == null)
            {
                return RedirectToAction("login", "user");
            }
            else if (channel == null || channel.administrator_id != administrator.id)
            {
                return RedirectToAction("index", "user");
            }

            // Delete the channel and all the posts connected to this post (CASCADE)
            Int32 errorCode = Channel.DeleteOnId(id);

            if(errorCode == 0)
            {
                DeleteChannelFiles(id);
            }

            // Redirect the user to the list
            return RedirectToAction("index", "user");

        } // End of the delete_channel method

        // Follow a channel
        // GET: /user/follow_channel/1
        [HttpGet]
        public ActionResult follow_channel(Int32 id = 0)
        {
            // Get the signed in user
            Administrator user = Administrator.GetSignedInAdministrator();

            // Check if the post request is valid
            if (user == null)
            {
                return RedirectToAction("login", "user");
            }

            // Get the followed channel
            ChannelFollower channelFollower = ChannelFollower.GetOneById(id, user.id);

            // Make sure that the post does not exist
            if (id != 0 && channelFollower == null)
            {
                // Create the channel follower
                channelFollower = new ChannelFollower();
                channelFollower.channel_id = id;
                channelFollower.administrator_id = user.id;

                // Add the channel follower
                ChannelFollower.Add(channelFollower);

                // Update followers for the channel
                Channel.UpdateFollowers(id);
            }

            // Return a empty result
            return new EmptyResult();

        } // End of the follow_channel method

        // Delete a followed channel
        // GET: /user/delete_followed_channel/1
        [HttpGet]
        public ActionResult delete_followed_channel(Int32 id = 0)
        {
            // Get the signed in user
            Administrator user = Administrator.GetSignedInAdministrator();

            // Check if the post request is valid
            if (user == null)
            {
                return RedirectToAction("login", "user");
            }

            // Get the followed channel
            ChannelFollower channelFollower = ChannelFollower.GetOneById(id, user.id);

            // Delete the followed channel
            if (channelFollower != null && channelFollower.administrator_id == user.id)
            {
                // Delete the followed channel
                ChannelFollower.DeleteOnId(id, user.id);

                // Update followers for the channel
                Channel.UpdateFollowers(id);
            }

            // Return the edit ratings view
            return RedirectToAction("followed_channels");

        } // End of the delete_followed_channel method

        // Get followed channels
        // GET: /user/followed_channels
        [HttpGet]
        public ActionResult followed_channels()
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get the signed-in administrator
            Administrator user = Administrator.GetSignedInAdministrator(currentDomain.front_end_language);

            // Check if the user is signed in
            if (user == null)
            {
                user = Administrator.GetSignedInAdministrator();
                if (user == null)
                {
                    return RedirectToAction("login", "user");
                }
            }

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(2);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("followed_channels"), "/user/followed_channels"));

            // Shared form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Specific form values
            ViewBag.User = user;
            ViewBag.UserSettings = (Dictionary<string, string>)Session["UserSettings"];
            
            // Return the view
            return View();

        } // End of the followed_channels method

        // Get followers
        // GET: /user/followers/5
        [HttpGet]
        public ActionResult followers(Int32 id = 0)
        {
            // Get the current domain
            Domain currentDomain = Tools.GetCurrentDomain();

            // Get the signed-in administrator
            Administrator user = Administrator.GetSignedInAdministrator(currentDomain.front_end_language);

            // Check if the user is signed in
            if (user == null)
            {
                user = Administrator.GetSignedInAdministrator();
                if (user == null)
                {
                    return RedirectToAction("login", "user");
                }
            }

            // Get the channel
            Channel channel = Channel.GetOneById(id);

            // Make sure that the channel not is null
            if(channel == null)
            {
                return RedirectToAction("index", "user");
            }
            else if (channel.administrator_id != user.id)
            {
                return RedirectToAction("index", "user");
            }

            // Get the translated texts
            KeyStringList tt = StaticText.GetAll(currentDomain.front_end_language, "id", "ASC");

            // Create the bread crumb list
            List<BreadCrumb> breadCrumbs = new List<BreadCrumb>(3);
            breadCrumbs.Add(new BreadCrumb(tt.Get("start_page"), "/"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("my_pages"), "/user"));
            breadCrumbs.Add(new BreadCrumb(tt.Get("followers"), "/user/followers/" + id.ToString()));

            // Shared form values
            ViewBag.BreadCrumbs = breadCrumbs;
            ViewBag.TranslatedTexts = tt;
            ViewBag.CurrentDomain = currentDomain;
            ViewBag.CurrentLanguage = Language.GetOneById(currentDomain.front_end_language);
            ViewBag.CultureInfo = Tools.GetCultureInfo(ViewBag.CurrentLanguage);

            // Specific form values
            ViewBag.User = user;
            ViewBag.Channel = channel;
            
            // Return the view
            return View();

        } // End of the followers method

        #endregion

        #region Helper methods

        /// <summary>
        /// Update the administrator image
        /// </summary>
        /// <param name="id">The administrator id</param>
        /// <param name="mainImage">The posted main image file</param>
        private void UpdateImage(Int32 id, HttpPostedFileBase mainImage)
        {
            // Create directory strings
            string directoryUrl = Server.MapPath("/Content/administrators/" + (id / 100).ToString() + "/" + id.ToString() + "/");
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

        } // End of the UpdateImage method

        /// <summary>
        /// Update the video image
        /// </summary>
        /// <param name="id">The id of a channel</param>
        /// <param name="mainImage">The posted main image file</param>
        private void UpdateVideoImage(Int32 id, HttpPostedFileBase mainImage)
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

        } // End of the UpdateVideoImage method

        /// <summary>
        /// Delete all the files for a channel
        /// </summary>
        /// <param name="id">The id of a channel</param>
        private void DeleteChannelFiles(Int32 id)
        {
            // Define the directory url
            string directory = Server.MapPath("/Content/channels/" + (id / 100).ToString() + "/" + id.ToString());

            // Delete the directory if it exists
            if (System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.Delete(directory, true);
            }

        } // End of the DeleteChannelFiles method

        #endregion

    } // End of the class

} // End of the namespace