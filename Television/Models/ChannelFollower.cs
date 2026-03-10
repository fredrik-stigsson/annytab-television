using System;
using System.Collections.Generic;
using System.Data.SqlClient;

/// <summary>
/// This class represent a follower to a channel
/// </summary>
public class ChannelFollower
{
    #region Variables

    public Int32 channel_id;
    public Int32 administrator_id;

    #endregion

    #region Constructors

    /// <summary>
    /// Create a new channel follower with default properties
    /// </summary>
    public ChannelFollower()
    {
        // Set values for instance variables
        this.channel_id = 0;
        this.administrator_id = 0;

    } // End of the constructor

    /// <summary>
    /// Create a new channel follower from a reader
    /// </summary>
    /// <param name="reader">A reference to a reader</param>
    public ChannelFollower(SqlDataReader reader)
    {
        // Set values for instance variables
        this.channel_id = Convert.ToInt32(reader["channel_id"]);
        this.administrator_id = Convert.ToInt32(reader["administrator_id"]);

    } // End of the constructor

    #endregion

    #region Insert methods

    /// <summary>
    /// Add one post
    /// </summary>
    /// <param name="post">A reference to a post</param>
    public static void Add(ChannelFollower post)
    {
        // Create the connection and the sql statement
        string connection = Tools.GetConnectionString();
        string sql = "INSERT INTO dbo.channels_followers (channel_id, administrator_id) "
            + "VALUES (@channel_id, @administrator_id);";

        // The using block is used to call dispose automatically even if there are is a exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are is a exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@channel_id", post.channel_id);
                cmd.Parameters.AddWithValue("@administrator_id", post.administrator_id);

                // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                // avoid having our application crash in such cases
                try
                {
                    // Open the connection
                    cn.Open();

                    // Execute the insert
                    cmd.ExecuteNonQuery();

                }
                catch (Exception e)
                {
                    throw e;
                }
            }
        }

    } // End of the Add method

    #endregion

    #region Count methods

    /// <summary>
    /// Count the number of followed channels by administrator id
    /// </summary>
    /// <param name="administratorId">The administrator id</param>
    /// <param name="languageId">The id of a language</param>
    /// <returns>The number of posts as an int</returns>
    public static Int32 GetChannelCountByAdministratorId(Int32 administratorId, Int32 languageId)
    {
        // Create the variable to return
        Int32 count = 0;

        // Create the connection string and the select statement
        string connection = Tools.GetConnectionString();
        string sql = "SELECT COUNT(id) AS count FROM dbo.channels AS C INNER JOIN dbo.channels_followers AS F ON F.channel_id = C.id " 
            + "WHERE F.administrator_id = @administrator_id AND C.language_id = @language_id;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are an exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@administrator_id", administratorId);
                cmd.Parameters.AddWithValue("@language_id", languageId);

                // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                // avoid having our application crash in such cases.
                try
                {
                    // Open the connection
                    cn.Open();

                    // Execute the select statment
                    count = Convert.ToInt32(cmd.ExecuteScalar());

                }
                catch (Exception e)
                {
                    throw e;
                }
            }
        }

        // Return the count
        return count;

    } // End of the GetCountByAdministratorId method

    /// <summary>
    /// Count the number of followers for a channel
    /// </summary>
    /// <param name="channelId">A channel id</param>
    /// <param name="languageId">The id of a language</param>
    /// <returns>The number of posts as an int</returns>
    public static Int32 GetAdministratorCountByChannelId(Int32 channelId, Int32 languageId)
    {
        // Create the variable to return
        Int32 count = 0;

        // Create the connection string and the select statement
        string connection = Tools.GetConnectionString();
        string sql = "SELECT COUNT(id) AS count FROM dbo.administrators AS A INNER JOIN dbo.channels_followers AS F ON F.administrator_id = A.id " 
            + "INNER JOIN dbo.administrators_detail AS D ON F.administrator_id = D.administrator_id WHERE F.channel_id = @channel_id AND D.language_id = @language_id;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are an exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@channel_id", channelId);
                cmd.Parameters.AddWithValue("@language_id", languageId);

                // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                // avoid having our application crash in such cases.
                try
                {
                    // Open the connection
                    cn.Open();

                    // Execute the select statment
                    count = Convert.ToInt32(cmd.ExecuteScalar());

                }
                catch (Exception e)
                {
                    throw e;
                }
            }
        }

        // Return the count
        return count;

    } // End of the GetCountByChannelId method

    #endregion

    #region Get methods

    /// <summary>
    /// Get one channel follower by id
    /// </summary>
    /// <param name="channelId">The id of a channel</param>
    /// <param name="administratorId">The administrator id</param>
    /// <returns>A reference to a post</returns>
    public static ChannelFollower GetOneById(Int32 channelId, Int32 administratorId)
    {
        // Create the post to return
        ChannelFollower post = null;

        // Create the connection and the sql statement
        string connection = Tools.GetConnectionString();
        string sql = "SELECT * FROM dbo.channels_followers WHERE channel_id = @channel_id AND administrator_id = @administrator_id;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are an exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@channel_id", channelId);
                cmd.Parameters.AddWithValue("@administrator_id", administratorId);

                // Create a MySqlDataReader
                SqlDataReader reader = null;

                // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                // avoid having our application crash in such cases.
                try
                {
                    // Open the connection.
                    cn.Open();

                    // Fill the reader with one row of data.
                    reader = cmd.ExecuteReader();

                    // Loop through the reader as long as there is something to read and add values
                    while (reader.Read())
                    {
                        post = new ChannelFollower(reader);
                    }
                }
                catch (Exception e)
                {
                    throw e;
                }
                finally
                {
                    // Call Close when done reading to avoid memory leakage.
                    if (reader != null)
                        reader.Close();
                }
            }
        }

        // Return the post
        return post;

    } // End of the GetOneById method

    /// <summary>
    /// Get channels by administrator id
    /// </summary>
    /// <param name="administratorId">The administrator id</param>
    /// <param name="languageId">The id of a language</param>
    /// <param name="pageSize">The number of posts on one page</param>
    /// <param name="pageNumber">The page number of a page from 1 and above</param>
    /// <param name="sortField">The field to sort on</param>
    /// <param name="sortOrder">The sort order</param>
    /// <returns>A list of channels</returns>
    public static List<Channel> GetChannelsByAdministratorId(Int32 administratorId, Int32 languageId, Int32 pageSize, Int32 pageNumber, string sortField, string sortOrder)
    {
        // Make sure that sort variables are valid
        sortField = Channel.GetValidSortField(sortField);
        sortOrder = Channel.GetValidSortOrder(sortOrder);

        // Create the list to return
        List<Channel> posts = new List<Channel>(pageSize);

        // Create the connection string and the select statement
        string connection = Tools.GetConnectionString();
        string sql = "SELECT *, C.title AS relevance FROM dbo.channels AS C INNER JOIN dbo.channels_followers AS F ON F.channel_id = C.id WHERE "
            + "F.administrator_id = @administrator_id AND C.language_id = @language_id "
            + "ORDER BY " + sortField + " " + sortOrder + " OFFSET @pageNumber ROWS FETCH NEXT @pageSize ROWS ONLY;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are an exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@administrator_id", administratorId);
                cmd.Parameters.AddWithValue("@language_id", languageId);
                cmd.Parameters.AddWithValue("@pageNumber", (pageNumber - 1) * pageSize);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);

                // Create a reader
                SqlDataReader reader = null;

                // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                // avoid having our application crash in such cases.
                try
                {
                    // Open the connection.
                    cn.Open();

                    // Fill the reader with data from the select command.
                    reader = cmd.ExecuteReader();

                    // Loop through the reader as long as there is something to read.
                    while (reader.Read())
                    {
                        posts.Add(new Channel(reader));
                    }

                }
                catch (Exception e)
                {
                    throw e;
                }
                finally
                {
                    // Call Close when done reading to avoid memory leakage.
                    if (reader != null)
                        reader.Close();
                }
            }
        }

        // Return the list of posts
        return posts;

    } // End of the GetChannelsByAdministratorId method

    /// <summary>
    /// Get administrators by channel id
    /// </summary>
    /// <param name="channelId">The id of channel</param>
    /// <param name="languageId">The id of a language</param>
    /// <param name="pageSize">The number of posts on one page</param>
    /// <param name="pageNumber">The page number of a page from 1 and above</param>
    /// <param name="sortField">The field to sort on</param>
    /// <param name="sortOrder">The sort order</param>
    /// <returns>A list of ratings</returns>
    public static List<Administrator> GetAdministratorsByChannelId(Int32 channelId, Int32 languageId, Int32 pageSize, Int32 pageNumber, string sortField, string sortOrder)
    {
        // Make sure that sort variables are valid
        sortField = Administrator.GetValidSortField(sortField);
        sortOrder = Administrator.GetValidSortOrder(sortOrder);

        // Create the list to return
        List<Administrator> posts = new List<Administrator>(pageSize);

        // Create the connection string and the select statement
        string connection = Tools.GetConnectionString();
        string sql = "SELECT * FROM dbo.administrators AS A INNER JOIN dbo.channels_followers AS F ON F.administrator_id = A.id "
            + "INNER JOIN dbo.administrators_detail AS D ON F.administrator_id = D.administrator_id WHERE F.channel_id = @channel_id "
            + "AND D.language_id = @language_id ORDER BY " + sortField + " " + sortOrder 
            + " OFFSET @pageNumber ROWS FETCH NEXT @pageSize ROWS ONLY;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are an exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@channel_id", channelId);
                cmd.Parameters.AddWithValue("@language_id", languageId);
                cmd.Parameters.AddWithValue("@pageNumber", (pageNumber - 1) * pageSize);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);

                // Create a reader
                SqlDataReader reader = null;

                // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                // avoid having our application crash in such cases.
                try
                {
                    // Open the connection.
                    cn.Open();

                    // Fill the reader with data from the select command.
                    reader = cmd.ExecuteReader();

                    // Loop through the reader as long as there is something to read.
                    while (reader.Read())
                    {
                        posts.Add(new Administrator(reader));
                    }
                }
                catch (Exception e)
                {
                    throw e;
                }
                finally
                {
                    // Call Close when done reading to avoid memory leakage.
                    if (reader != null)
                        reader.Close();
                }
            }
        }

        // Return the list of posts
        return posts;

    } // End of the GetAdministratorsByChannelId method

    #endregion

    #region Delete methods

    /// <summary>
    /// Delete a post on id
    /// </summary>
    /// <param name="channelId">The id of a channel</param>
    /// <param name="administratorId">The administrator id</param>
    /// <returns>An error code</returns>
    public static Int32 DeleteOnId(Int32 channelId, Int32 administratorId)
    {
        // Create the connection and the sql statement
        string connection = Tools.GetConnectionString();
        string sql = "DELETE FROM dbo.channels_followers WHERE channel_id = @channel_id AND administrator_id = @administrator_id;";

        // The using block is used to call dispose automatically even if there is a exception
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there is a exception
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@channel_id", channelId);
                cmd.Parameters.AddWithValue("@administrator_id", administratorId);

                // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                // avoid having our application crash in such cases
                try
                {
                    // Open the connection.
                    cn.Open();

                    // Execute the update
                    cmd.ExecuteNonQuery();

                }
                catch (SqlException e)
                {
                    // Check for a foreign key constraint error
                    if (e.Number == 547)
                    {
                        return 5;
                    }
                    else
                    {
                        throw e;
                    }
                }
                catch (Exception e)
                {
                    throw e;
                }
            }
        }

        // Return the code for success
        return 0;

    } // End of the DeleteOnId method

    #endregion

} // End of the class