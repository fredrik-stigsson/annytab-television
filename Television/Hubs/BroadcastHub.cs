using System;
using System.Collections.Generic;
using Microsoft.AspNet.SignalR;
using System.Threading.Tasks;

namespace Annytab.Television
{
    /// <summary>
    /// This class handles communication between broadcasters and viewers
    /// </summary>
    public class BroadcastHub : Hub
    {
        #region Communication methods

        /// <summary>
        /// Start a broadcast
        /// </summary>
        public void StartBroadcast(Int32 channelId)
        {
            // Delete all broadcasters in the channel
            Broadcaster.DeleteOnChannelId(channelId);

            // Get the id of the user
            string id = Context.ConnectionId;
            
            // Create the sender
            Broadcaster sender = new Broadcaster();
            sender.id = id;
            sender.is_initiator = true;
            sender.time_of_entrance = DateTime.UtcNow;
            sender.channel_id = channelId;
            sender.broadcaster_id = "Broadcaster";
            sender.number_of_viewers = 0;

            // Add the broadcaster
            Broadcaster.Add(sender);

            // Send a message to the client
            Clients.Caller.addStream();

        } // End of the StartBroadcast method

        /// <summary>
        /// Ask to join a broadcast
        /// </summary>
        public void AskToJoinBroadcast(Int32 channelId)
        {
            // Get the id of the user
            string id = Context.ConnectionId;

            // Get the viewer
            Broadcaster viewer = Broadcaster.GetById(id);
            bool viewerExists = true;

            // Check if the viewer exists
            if(viewer == null)
            {
                // The viewer does not exist
                viewerExists = false;

                // Create a new viewer
                viewer = new Broadcaster();
                viewer.id = id;
                viewer.is_initiator = false;
                viewer.time_of_entrance = DateTime.UtcNow;
                viewer.channel_id = channelId;
                viewer.number_of_viewers = 0;
            }

            // Get the list of channel members
            List<Broadcaster> channelMembers = Broadcaster.GetByChannelId(channelId);

            // Get the first available broadcaster
            Broadcaster firstAvailableBroadcaster = GetFirstAvailableBroadcaster(id, channelMembers);

            // Make sure that first available broadcaster not is null
            if(firstAvailableBroadcaster != null)
            {
                // Add the broadcaster to the viewer
                viewer.broadcaster_id = firstAvailableBroadcaster.id;

                // Add a viewer to the broadcaster
                firstAvailableBroadcaster.number_of_viewers++;

                // Add or update the viewer
                if(viewerExists == false)
                {
                    Broadcaster.Add(viewer);
                }
                else if (viewerExists == true)
                {
                    Broadcaster.Update(viewer);
                }

                // Update the first available broadcaster
                Broadcaster.Update(firstAvailableBroadcaster);

                // Send a message to the broadcaster and the viewer
                Clients.Client(firstAvailableBroadcaster.id).createOutputPeerConnection(viewer.id);
                Clients.Caller.createInputPeerConnection(firstAvailableBroadcaster.id);
            }

        } // End of the JoinBroadcast method

        /// <summary>
        /// Send an ice candidate to another peer
        /// </summary>
        public void SendIceCandidate(string toUserId, object data)
        {
            // Get the id of the user
            string fromUserId = Context.ConnectionId;

            // Send the ice candidate to the user
            Clients.Client(toUserId).getIceCandidate(fromUserId, data);

        } // End of the SendIceCandidate method

        /// <summary>
        /// Send an offer to another peer
        /// </summary>
        public void SendOffer(string toUserId, object data)
        {
            // Get the id of the user
            string fromUserId = Context.ConnectionId;

            // Send the offer to the user
            Clients.Client(toUserId).getOffer(fromUserId, data);

        } // End of the SendOffer method

        /// <summary>
        /// Send an answer to offerer
        /// </summary>
        public void SendAnswer(string toUserId, object data)
        {
            // Get the id of the user
            string fromUserId = Context.ConnectionId;

            // Send the answer to the user
            Clients.Client(toUserId).getAnswer(fromUserId, data);

        } // End of the SendAnswer method

        /// <summary>
        /// End a broadcast
        /// </summary>
        public void EndBroadcast(Int32 channelId)
        {
            // Get all the channel members
            List<Broadcaster> channelMembers = Broadcaster.GetByChannelId(channelId);

            // Loop all the channel members and send a message
            for (int i = 0; i < channelMembers.Count; i++)
            {
                // Send a message to the client
                Clients.Client(channelMembers[i].id).broadcastEnded();
            }

            // Remove all of the members in the channel
            Broadcaster.DeleteOnChannelId(channelId);

        } // End of the EndBroadcast method

        /// <summary>
        /// A request to get statistics
        /// </summary>
        public void RequestStatistics(Int32 channelId)
        {
            // Get all the members of the channel
            List<Broadcaster> channelMembers = Broadcaster.GetByChannelId(channelId);

            // Get the count of viewers
            Int32 count = channelMembers.Count - 1;

            // Loop all the channel members and send statistics
            for (int i = 0; i < channelMembers.Count; i++)
            {
                Clients.Client(channelMembers[i].id).getStatistics(count);
            }

        } // End of the SendStatistics method

        #endregion

        #region Events

        /// <summary>
        /// This method is called when a user disconnects from the broadcast
        /// </summary>
        public override Task OnDisconnected(bool stopCalled)
        {
            // Get the id and the name of the user
            string id = Context.ConnectionId;

            // Get the user
            Broadcaster user = Broadcaster.GetById(id);

            // Return if the user is null
            if(user == null)
            {
                return base.OnDisconnected(stopCalled);
            }

            // Get all the channel members
            List<Broadcaster> channelMembers = Broadcaster.GetByChannelId(user.channel_id);

            // Check if the user is initiator or not
            if(user.is_initiator == true)
            {
                // Loop all the channel members and send a message
                for (int i = 0; i < channelMembers.Count; i++)
                {
                    // Send a message to the client
                    Clients.Client(channelMembers[i].id).broadcastEnded();
                }

                // Remove all of the members in the channel
                Broadcaster.DeleteOnChannelId(user.channel_id);
            }
            else
            {
                // Get all the viewers
                List<Broadcaster> viewers = new List<Broadcaster>(10);

                // Get all the viewers
                for (int i = 0; i < channelMembers.Count; i++)
                {
                    if (channelMembers[i].broadcaster_id == id)
                    {
                        viewers.Add(channelMembers[i]);
                    }
                }

                // Remove the user
                Broadcaster.DeleteOnId(id);

                // Send a message to all channel members
                for (int i = 0; i < channelMembers.Count; i++)
                {
                    // Check if the channel member is a viewer or not
                    if (isViewer(channelMembers[i].id, viewers) == true)
                    {
                        // Send a message to rejoin the broadcast
                        Clients.Client(channelMembers[i].id).broadcasterLeft(id);
                    }
                    else
                    {
                        // Send a message to stop the connection
                        Clients.Client(channelMembers[i].id).peerLeft(id);
                    }
                }

                // Get the broadcaster id
                string broadcasterId = "";
                for (int i = 0; i < channelMembers.Count; i++)
                {
                    // Get the viewer
                    if (channelMembers[i].id == id)
                    {
                        broadcasterId = channelMembers[i].broadcaster_id;
                        break;
                    }
                }

                // Get the broadcaster
                for (int i = 0; i < channelMembers.Count; i++)
                {
                    // Get the viewer
                    if (channelMembers[i].id == broadcasterId)
                    {
                        // Get the broadcaster
                        Broadcaster broadcaster = channelMembers[i];

                        // Update the viewer count
                        broadcaster.number_of_viewers -= 1;

                        // Update the broadcaster
                        Broadcaster.Update(broadcaster);

                        // Break out from the loop
                        break;
                    }
                }
            }
            
            // Call the base method
            return base.OnDisconnected(stopCalled);

        } // End of the OnDisconnected method

        #endregion

        #region Helper methods

        /// <summary>
        /// Get the first available broadcaster
        /// </summary>
        private Broadcaster GetFirstAvailableBroadcaster(string viewerId, List<Broadcaster> channelMembers)
        {
            // Create the variable to return
            Broadcaster firstResult = null;

            // Loop the list of channel members
            for(int i = 0; i < channelMembers.Count; i++)
            {
                // Get the broadcaster
                Broadcaster broadcaster = channelMembers[i];

                // Make sure that the broadcaster not is the viewer
                if(broadcaster.id == viewerId)
                {
                    continue;
                }

                // Check if the broadcaster has less than 3 viewers
                if (broadcaster.number_of_viewers < 3)
                {
                    firstResult = broadcaster;
                    break;
                }
            }

            // Return the first available broadcaster, null if none is found
            return firstResult;

        } // End of the GetFirstAvailableBroadcaster method

        /// <summary>
        /// Check if a channel member is a viewer
        /// </summary>
        private bool isViewer(string userId, List<Broadcaster> viewers)
        {
            // Create the boolean to return
            bool isViewer = false;

            // Check if the member is a viewer
            for(int i = 0; i < viewers.Count;i++)
            {
                if (viewers[i].id == userId)
                {
                    // The user is a viewer
                    isViewer = true;
                    break;
                }
            }

            // Return the boolean
            return isViewer;

        } // End of the isViewer method

        #endregion

    } // End of the class

} // End of the namespace