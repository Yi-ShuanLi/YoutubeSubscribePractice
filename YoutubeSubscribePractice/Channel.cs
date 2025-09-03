using RxSubject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeSubscribePractice
{
    public class Channel
    {
        public string ChannelName { get; set; } = "";

        public Channel(string channelName)
        {
            this.ChannelName = channelName;
        }
        private Subject<Video> channel = new Subject<Video>();
        /// <summary>
        /// 給youtuber頁面發布影片用，透過Vido的傳入，
        /// 對應到User物件的(User.Subscribe)方法一樣也是Vido傳入的函數
        /// 最終渲染時，有video 與user所有資料被MessageHandler一起丟到訊息大廳
        /// </summary>
        /// <param name="video"></param>
        public void PublishVideo(Video video)
        {
            channel.Next(video);
        }
        /// <summary>
        /// 從 UserForm 讓user透過(user.方法)放入Action參數中，
        /// 這樣就可以去取得user其他欄位如userName
        /// 並且input為video，這樣(user.方法)同時可以得到userName與vido
        /// 
        /// </summary>
        /// <param name="next"></param>
        /// <param name="error"></param>
        /// <param name="complated"></param>
        /// <returns>回傳值為Subscription主要功能是 Subscription.Unsubscribe() 退訂方法</returns>
        public Subscription<Video> SubscribeToChannel(Action<Video> next, Action<string> error = null, Action complated = null)
        {
            return channel.Subscribe(next, error, complated);
        }
    }
}
