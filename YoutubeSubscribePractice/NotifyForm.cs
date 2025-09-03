using RxSubject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YoutubeSubscribePractice
{
    public partial class NotifyForm : Form
    {
        internal Youtuber youtuber = new Youtuber();
        public NotifyForm()
        {
            InitializeComponent();
        }

        private void NotifyForm_Load(object sender, EventArgs e)
        {
            // 綁定註冊方法，MessageHandler 
            MessageHandler.OnReceiveMessage(SubscribeMessage);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm(youtuber.channels);
            userForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            YoutubeForm youtubeForm = new YoutubeForm(youtuber);
            youtubeForm.Show();
        }
        /// <summary>
        /// 接收並顯示所以需要放在訊息大廳的資料，Message去傳遞渲染
        /// </summary>
        /// <param name="message"></param>
        private void SubscribeMessage(Message message)
        {
            FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel();
            Label label = new Label();
            label.Font = new System.Drawing.Font("微軟正黑體", 15.75F);
            label.AutoSize = true;
            label.Text = message.Context;
            flowLayoutPanel.Controls.Add(label);
            flowLayoutPanel.Width = flowLayoutPanel2.Width;
            flowLayoutPanel.Height = 100;
            if (message.SenderType == SenderType.User)
                flowLayoutPanel2.Controls.Add(flowLayoutPanel);
            else flowLayoutPanel1.Controls.Add(flowLayoutPanel);
        }

    }
}
