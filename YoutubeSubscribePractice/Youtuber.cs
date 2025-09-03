using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeSubscribePractice
{
    public class Youtuber
    {

        public List<Channel> channels = new List<Channel>();
        public void AddChannel(Channel channel)
        {
            channels.Add(channel);
        }
        public Youtuber()
        {
            channels.Add(new Channel("寶可夢頻道"));
            channels.Add(new Channel("皮卡丘的日常vlog"));
            channels.Add(new Channel("妙蛙種子的日常vlog"));
            channels.Add(new Channel("傑尼龜的日常vlog"));
            channels.Add(new Channel("小火龍的日常vlog"));
        }
        /// <summary>
        /// 發布影片，input 標題及內容，裝成Video請Channel去發布
        /// </summary>
        /// <param name="titleName"></param>
        /// <param name="context"></param>
        public void PushVideo(string titleName, string context, string channelName)
        {
            //每次發布填入的影片為單次生效，因此vido new在方法裡
            Channel channel = channels.FirstOrDefault(x => x.ChannelName == channelName);
            Video video = new Video(titleName, channel.ChannelName, context);
            channel.PublishVideo(video);
        }
    }
}
