using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.SignalR;
using Pros.RSM.Business.Models.Security;
using System.Threading.Tasks;
using Pros.RSM.Business.Models.ViewModels;

namespace Pros.RSM.UI
{
    public class NotificationHub : Hub
    {
        private readonly static ConnectionMapping<string> _connections =
           new ConnectionMapping<string>();

        public static void PushNotification(NotificationDataViewModel model)
        {
            IHubContext context = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();
            foreach (int UserKey in model.PushNotificationUserkeys)
            {
                context.Clients.Clients(_connections.GetConnections(UserKey.ToString()).ToList()).pushNotification(model.PushNotificationTitle, model.PushNotificationContent, model.PushNotificationType);
            }

        }
        public override Task OnConnected()
        {
            HRSuitePrincipal userData = (HRSuitePrincipal)Context.User;
            if (userData != null)
            {
                _connections.Add(userData.UserKey.ToString(), Context.ConnectionId);
            }
            return base.OnConnected();

        }

        public override Task OnReconnected()
        {
            HRSuitePrincipal userData = (HRSuitePrincipal)Context.User;

            if (userData != null && !_connections.GetConnections(userData.UserKey.ToString()).Contains(Context.ConnectionId))
            {
                _connections.Add(userData.UserKey.ToString(), Context.ConnectionId);
            }

            return base.OnReconnected();
        }
        public override Task OnDisconnected(bool stopCalled)
        {
            HRSuitePrincipal userData = (HRSuitePrincipal)Context.User;
            if (userData != null)
            {
                _connections.Remove(userData.UserKey.ToString(), Context.ConnectionId);
            }
            return base.OnDisconnected(stopCalled);
        }
    }
}