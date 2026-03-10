using System;
using System.Collections.Generic;
using System.Data.SqlClient;

/// <summary>
/// This class represent a user in a broadcast
/// </summary>
public class Broadcaster
{
    #region Variables

    public string id;
    public bool is_initiator;
    public DateTime time_of_entrance;
    public Int32 channel_id;
    public string broadcaster_id;
    public Int32 number_of_viewers;

    #endregion

    #region Constructors

    /// <summary>
    /// Create a new broadcaster with default properties
    /// </summary>
    public Broadcaster()
    {
        // Set values for instance variables
        this.id = "";
        this.is_initiator = false;
        this.time_of_entrance = new DateTime(2000, 1, 1);
        this.channel_id = 0;
        this.broadcaster_id = "";
        this.number_of_viewers = 0;

    } // End of the constructor

    /// <summary>
    /// Create a new broadcaster from a reader
    /// </summary>
    public Broadcaster(SqlDataReader reader)
    {
        // Set values for instance variables
        this.id = reader["id"].ToString();
        this.is_initiator = Convert.ToBoolean(reader["is_initiator"]);
        this.time_of_entrance = Convert.ToDateTime(reader["time_of_entrance"]);
        this.channel_id = Convert.ToInt32(reader["channel_id"]);
        this.broadcaster_id = reader["broadcaster_id"].ToString();
        this.number_of_viewers = Convert.ToInt32(reader["number_of_viewers"]);

    } // End of the constructor

    #endregion

    #region Insert methods

    /// <summary>
    /// Add a broadcaster
    /// </summary>
    /// <param name="post">A reference to a broadcaster post</param>
    public static void Add(Broadcaster post)
    {
        // Create the connection and the sql statement
        string connection = Tools.GetConnectionString();
        string sql = "INSERT INTO dbo.broadcasters (id, is_initiator, time_of_entrance, channel_id, broadcaster_id, number_of_viewers) "
            + "VALUES (@id, @is_initiator, @time_of_entrance, @channel_id, @broadcaster_id, @number_of_viewers);";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are an exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@id", post.id);
                cmd.Parameters.AddWithValue("@is_initiator", post.is_initiator);
                cmd.Parameters.AddWithValue("@time_of_entrance", post.time_of_entrance);
                cmd.Parameters.AddWithValue("@channel_id", post.channel_id);
                cmd.Parameters.AddWithValue("@broadcaster_id", post.broadcaster_id);
                cmd.Parameters.AddWithValue("@number_of_viewers", post.number_of_viewers);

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

    #region Update methods

    /// <summary>
    /// Update a broadcaster
    /// </summary>
    /// <param name="post">A reference to a broadcaster post</param>
    public static void Update(Broadcaster post)
    {
        // Create the connection and the sql statement
        string connection = Tools.GetConnectionString();
        string sql = "UPDATE dbo.broadcasters SET is_initiator = @is_initiator, time_of_entrance = @time_of_entrance, "
            + "channel_id = @channel_id, broadcaster_id = @broadcaster_id, number_of_viewers = @number_of_viewers "
            + "WHERE id = @id;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are an exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@id", post.id);
                cmd.Parameters.AddWithValue("@is_initiator", post.is_initiator);
                cmd.Parameters.AddWithValue("@time_of_entrance", post.time_of_entrance);
                cmd.Parameters.AddWithValue("@channel_id", post.channel_id);
                cmd.Parameters.AddWithValue("@broadcaster_id", post.broadcaster_id);
                cmd.Parameters.AddWithValue("@number_of_viewers", post.number_of_viewers);

                // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                // avoid having our application crash in such cases.
                try
                {
                    // Open the connection.
                    cn.Open();

                    // Execute the update
                    cmd.ExecuteNonQuery();

                }
                catch (Exception e)
                {
                    throw e;
                }
            }
        }

    } // End of the Update method

    #endregion

    #region Get methods

    /// <summary>
    /// Get a broadcaster by id
    /// </summary>
    /// <param name="id">The id of a broadcaster</param>
    /// <returns>A reference to a broadcaster</returns>
    public static Broadcaster GetById(string id)
    {
        // Create the post to return
        Broadcaster post = null;

        // Create the connection and the sql statement
        string connection = Tools.GetConnectionString();
        string sql = "SELECT * FROM dbo.broadcasters WHERE id = @id;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are an exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add a parameters
                cmd.Parameters.AddWithValue("@id", id);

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
                        post = new Broadcaster(reader);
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

    } // End of the getById method

    /// <summary>
    /// Get by channel id
    /// </summary>
    /// <param name="channelId">The id of a channel</param>
    /// <returns>A list with broadcasters</returns>
    public static List<Broadcaster> GetByChannelId(Int32 channelId)
    {
        // Create the list to return
        List<Broadcaster> posts = new List<Broadcaster>(10);

        // Create the connection string and the sql statement.
        string connection = Tools.GetConnectionString();
        string sql = "SELECT * FROM dbo.broadcasters WHERE channel_id = @channel_id ORDER BY time_of_entrance ASC;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there is a exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add a parameters
                cmd.Parameters.AddWithValue("@channel_id", channelId);

                // Create a MySqlDataReader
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
                        posts.Add(new Broadcaster(reader));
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

    } // End of the GetByChannelId method

    /// <summary>
    /// Get by broadcaster id
    /// </summary>
    /// <param name="channelId">The id of a channel</param>
    /// <param name="broadcasterId">The id of a broadcaster</param>
    /// <returns>A list with broadcasters</returns>
    public static List<Broadcaster> GetByBroadcasterId(Int32 channelId, string broadcasterId)
    {
        // Create the list to return
        List<Broadcaster> posts = new List<Broadcaster>(10);

        // Create the connection string and the sql statement.
        string connection = Tools.GetConnectionString();
        string sql = "SELECT * FROM dbo.broadcasters WHERE channel_id = @channel_id AND broadcaster_id = @broadcaster_id;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there is a exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add a parameters
                cmd.Parameters.AddWithValue("@channel_id", channelId);
                cmd.Parameters.AddWithValue("@broadcaster_id", broadcasterId);

                // Create a MySqlDataReader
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
                        posts.Add(new Broadcaster(reader));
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

    } // End of the GetByBroadcasterId method

    /// <summary>
    /// Get all broadcasters
    /// </summary>
    /// <returns>A list with broadcasters</returns>
    public static List<Broadcaster> GetAll()
    {
        // Create the list to return
        List<Broadcaster> posts = new List<Broadcaster>(10);

        // Create the connection string and the sql statement.
        string connection = Tools.GetConnectionString();
        string sql = "SELECT * FROM dbo.broadcasters;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there is a exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Create a MySqlDataReader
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
                        posts.Add(new Broadcaster(reader));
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

    } // End of the GetAll method

    #endregion

    #region Delete methods

    /// <summary>
    /// Delete a broadcaster on id
    /// </summary>
    /// <param name="id">The id of a broadcaster</param>
    public static void DeleteOnId(string id)
    {
        // Create the connection and the sql statement
        string connection = Tools.GetConnectionString();
        string sql = "DELETE FROM dbo.broadcasters WHERE id = @id;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are an exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@id", id);

                // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                // avoid having our application crash in such cases.
                try
                {
                    // Open the connection.
                    cn.Open();

                    // Execute the update
                    cmd.ExecuteNonQuery();

                }
                catch (Exception e)
                {
                    throw e;
                }
            }
        }

    } // End of the DeleteOnId method

    /// <summary>
    /// Delete broadcasters by channel id
    /// </summary>
    /// <param name="channelId">The id of a channel</param>
    public static void DeleteOnChannelId(Int32 channelId)
    {
        // Create the connection and the sql statement
        string connection = Tools.GetConnectionString();
        string sql = "DELETE FROM dbo.broadcasters WHERE channel_id = @channel_id;";

        // The using block is used to call dispose automatically even if there are an exception.
        using (SqlConnection cn = new SqlConnection(connection))
        {
            // The using block is used to call dispose automatically even if there are an exception.
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Add parameters
                cmd.Parameters.AddWithValue("@channel_id", channelId);

                // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                // avoid having our application crash in such cases.
                try
                {
                    // Open the connection.
                    cn.Open();

                    // Execute the update
                    cmd.ExecuteNonQuery();

                }
                catch (Exception e)
                {
                    throw e;
                }
            }
        }

    } // End of the DeleteOnChannelId method

    #endregion

} // End of the class