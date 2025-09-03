using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeSubscribePractice
{
    public class Video
    {
        public string VideoTitle;
        public string ChannelName;
        public string Context;
        public Video(string videoTitle, string channelName, string context)
        {
            VideoTitle = videoTitle;
            ChannelName = channelName;
            Context = context;
        }
    }
}
