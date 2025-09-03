using RxSubject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeSubscribePractice
{
    internal class User
    {
        public string UserName;
        /// <summary>
        /// 因為想要能夠獲得取消訂閱的功能，因此透過Subscription的屬性去存起來，在user訂閱時回傳的
        /// </summary>
        public Subscription<Video> Subscription { get; set; }
        public User(string userName)
        {
            UserName = userName;
        }
        /// <summary>
        /// 最終到channel訂閱去
        /// </summary>
        /// <param name="video"></param>
        public void Subscribe(Video video)
        {
            //List<int> list = null;
            //list.Add(123);
            MessageHandler.SendMessage(new Message(SenderType.User, $"會員{UserName}收到來自{video.ChannelName}最新上片通知：{video.VideoTitle}（{video.Context}）"));

        }
        public void ErrorHandel(String errorMessage)
        {
            Console.WriteLine($"Error!!!會員{UserName}發生錯誤!!" + errorMessage);
        }
    }
}
