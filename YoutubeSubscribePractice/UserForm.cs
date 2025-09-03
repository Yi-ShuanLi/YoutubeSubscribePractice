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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace YoutubeSubscribePractice
{
    public partial class UserForm : Form
    {
        Channel selectedChannel;
        Dictionary<Channel, List<User>> SubscriberDict = new Dictionary<Channel, List<User>>();

        private void UserForm_Load(object sender, EventArgs e)
        {

        }
        public UserForm(List<Channel> channels)
        {
            InitializeComponent();
            foreach (Channel channel in channels)
            {
                SubscriberDict.Add(channel, new List<User>());
            }
            selectedChannel = channels[0];
            comboBox1.DataSource = channels;
            comboBox1.DisplayMember = "ChannelName";


        }

        private void User_Subscribe_Click(object sender, EventArgs e)
        {

            selectedChannel = (Channel)comboBox1.SelectedItem;
            // 發出簡單的訂閱成功消息給訊息大廳
            MessageHandler.SendMessage(new Message(SenderType.User, userNameInputTextBox.Text + $"訂閱{selectedChannel.ChannelName}成功!"));
            // 把user訊息裝入user物件中
            User user = new User(userNameInputTextBox.Text);
            // user訂閱
            Subscription<Video> subscription = selectedChannel.SubscribeToChannel(user.Subscribe, user.ErrorHandel);
            // 把Subscription存入user物件
            user.Subscription = subscription;
            // 把user的名字存到dictionary
            if (SubscriberDict.ContainsKey(selectedChannel))
            {
                SubscriberDict[selectedChannel].Add(user);
            }
            else
            {
                List<User> first = new List<User>();
                first.Add(user);
                SubscriberDict.Add(selectedChannel, first);
            }
            FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel();
            flowLayoutPanel.Width = flowLayoutPanel1.Width;
            flowLayoutPanel.Height = 30;
            Label label = new Label();
            label.Text = userNameInputTextBox.Text + $"訂閱{selectedChannel.ChannelName}成功!";
            label.Font = new System.Drawing.Font("微軟正黑體", 12);
            label.AutoSize = true;
            Button button = new Button();
            button.Text = "退訂";
            button.Font = new System.Drawing.Font("微軟正黑體", 12);
            button.Click += User_UnSubscribe_Click;
            // 每個按鈕的tag存入user物件
            button.Tag = user;
            flowLayoutPanel.Controls.Add(label);
            flowLayoutPanel.Controls.Add(button);
            flowLayoutPanel1.Controls.Add(flowLayoutPanel);
            userNameInputTextBox.Text = "";
        }

        private void User_UnSubscribe_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            User user = button.Tag as User;
            user.Subscription.Unsubscribe();
            FlowLayoutPanel flowLayoutPanel = (FlowLayoutPanel)button.Parent;
            flowLayoutPanel1.Controls.Remove(flowLayoutPanel);
            MessageHandler.SendMessage(new Message(SenderType.User, user.UserName + $"退訂{selectedChannel.ChannelName}頻道成功!"));
            SubscriberDict[selectedChannel].Remove(user);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is Channel channel)
            {
                selectedChannel = channel;

                RefreshAllSubscriberArea();
            }

        }
        private void RefreshAllSubscriberArea()
        {
            flowLayoutPanel1.Controls.Clear();
            List<User> selectedChannelAllUser = SubscriberDict[selectedChannel];
            foreach (User user in selectedChannelAllUser)
            {
                FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel();
                flowLayoutPanel.Width = flowLayoutPanel1.Width;
                flowLayoutPanel.Height = 30;
                Label label = new Label();
                label.Text = user.UserName;
                label.Font = new System.Drawing.Font("微軟正黑體", 12);
                label.AutoSize = true;
                Button button = new Button();
                button.Text = "退訂";
                button.Font = new System.Drawing.Font("微軟正黑體", 12);
                button.Click += User_UnSubscribe_Click;
                // 每個按鈕的tag存入user物件
                button.Tag = user;
                flowLayoutPanel.Controls.Add(label);
                flowLayoutPanel.Controls.Add(button);
                flowLayoutPanel1.Controls.Add(flowLayoutPanel);
                userNameInputTextBox.Text = "";
            }
        }
    }
}
