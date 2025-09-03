using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeSubscribePractice
{
    internal class Message
    {
        //顯示訊息的地方
        public SenderType SenderType;
        //顯示內容
        public string Context;
        public Message(SenderType senderType, string context)
        {
            SenderType = senderType;
            Context = context;
        }
    }
}
