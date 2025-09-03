using RxSubject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YoutubeSubscribePractice
{
    internal class MessageHandler
    {
        /// <summary>
        /// 私有靜態欄位，Subject格式Message
        /// </summary>
        private static Subject<Message> messageSubject = new Subject<Message>();
        /// <summary>
        /// 靜態方法，就像工具箱一樣任何想傳遞給訊息大廳的資料，用Message包好後丟進來
        /// </summary>
        /// <param name="message"></param>
        public static void SendMessage(Message message)
        {
            messageSubject.Next(message);
        }
        /// <summary>
        /// 給訊息大廳的畫面顯示方法做綁定
        /// </summary>
        /// <param name="next"></param>
        /// <param name="error"></param>
        /// <param name="complated"></param>
        public static void OnReceiveMessage(Action<Message> next, Action<string> error = null, Action complated = null)
        {
            messageSubject.Subscribe(next, error, complated);
        }
    }
}
