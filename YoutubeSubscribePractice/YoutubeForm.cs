using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace YoutubeSubscribePractice
{
    public partial class YoutubeForm : Form
    {
        Youtuber youtuber;
        Channel selectedChannel;
        public YoutubeForm(Youtuber youtuber)
        {
            InitializeComponent();
            this.youtuber = youtuber;
            comboBox1.DataSource = youtuber.channels;
            comboBox1.DisplayMember = "ChannelName";

        }
        /// <summary>
        /// 當在前端輸入Title名字與影片內容時透過本class的youtuber欄位傳遞，並同步通知訊息大廳
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            MessageHandler.SendMessage(new Message(SenderType.Youtuber, selectedChannel.ChannelName.ToString() + "頻道推送最新影片!" + titleTextBox.Text + "(" + contextTextBox.Text + ")"));
            youtuber.PushVideo(titleTextBox.Text, contextTextBox.Text, selectedChannel.ChannelName);
        }

        private void YoutubeForm_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedChannel = comboBox1.SelectedItem as Channel;
        }
    }
}
