<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="AdminChat.aspx.cs" Inherits="FarmIQ.AdminChat" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
    Admin Chat
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h2>တိုက်ရိုက်စကားပြောဘောက်စ်</h2>

    <asp:HiddenField ID="hdnSessionId" runat="server" />
    <asp:HiddenField ID="hdnUserId" runat="server" />
    <asp:HiddenField ID="hdnAdminName" runat="server" />

    <div class="row">
        <!-- Waiting chats list -->
        <div class="col-md-4">
            <div class="card">
                <div class="card-header bg-success text-white">
                    Waiting Chats
                </div>
                <div class="card-body p-0">
                    <ul class="list-group list-group-flush" id="waitingChats">
                        <asp:Repeater ID="rpWaitingChats" runat="server" OnItemCommand="rpWaitingChats_ItemCommand">
                            <ItemTemplate>
                                <li class="list-group-item d-flex justify-content-between align-items-center">
                                    <%# Eval("Username") %>
                                    <asp:LinkButton ID="btnJoin" runat="server" CommandName="JoinChat" CommandArgument='<%# Eval("SessionID") %>' CssClass="btn btn-sm btn-success">Join</asp:LinkButton>
                                </li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                </div>
            </div>
        </div>

        <!-- Active chat window -->
        <div class="col-md-8">
            <div class="card">
                <div class="card-header bg-primary text-white d-flex justify-content-between align-items-center">
                    <asp:Label ID="lblActiveChatUser" runat="server">No active chat</asp:Label>
                    <asp:LinkButton ID="btnEndChat" runat="server" CssClass="btn btn-danger btn-sm" Visible="false" OnClick="btnEndChat_Click">
                        <i class="fas fa-times-circle me-1"></i> Chat အဆုံးသတ်ရန်
                    </asp:LinkButton>
                </div>
                <div class="card-body chat-window" style="height: 400px; overflow-y: auto;">
                    <div id="messagesList"></div>
                </div>
                <div class="card-footer">
                    <div class="input-group">
                        <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" Placeholder="Type a message..."></asp:TextBox>
                        <div class="input-group-append">
                            <asp:Button ID="btnSend" runat="server" Text="Send" OnClick="btnSend_Click" CssClass="btn btn-primary" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script src="scripts/jquery-3.7.1.min.js"></script>
    <script src="scripts/jquery.signalR-2.4.3.min.js"></script>
    <script src="signalr/hubs"></script>
    
    <script>
        $(function () {
            var chat = $.connection.chatHub;
            var currentUserId = parseInt($('#<%= hdnUserId.ClientID %>').val());
            var messagesList = $('#messagesList');

            chat.client.receiveMessage = function (senderId, message) {
                var isSystemMessage = senderId === 0;
                var senderName = (senderId === 0) ? 'System' : (senderId === currentUserId) ? 'You (Admin)' : 'User';
                var messageClass = (senderId === currentUserId) ? 'text-right' : 'text-left';
                var messageAlign = (senderId === currentUserId) ? 'alert-success' : 'alert-secondary';

                if (isSystemMessage) {
                    messagesList.append('<div class="text-center text-muted py-2"><small>' + message + '</small></div>');
                    if (message.includes("closed")) {
                        $('#<%= txtMessage.ClientID %>').prop('disabled', true);
                        $('#<%= btnSend.ClientID %>').prop('disabled', true);
                    }
                } else {
                    messagesList.append(
                        '<div class="' + messageClass + '">' +
                        '<div class="alert ' + messageAlign + ' d-inline-block rounded-pill">' +
                        '<strong>' + senderName + ':</strong> ' + message +
                        '</div>' +
                        '</div>'
                    );
                }
                scrollToBottom();
            };

            $.connection.hub.start().done(function () {
                var sessionId = parseInt($('#<%= hdnSessionId.ClientID %>').val());
                if (sessionId && sessionId !== 0) {
                    chat.server.joinSession(sessionId);
                    loadChatHistory(sessionId);
                }

                $('#<%= btnSend.ClientID %>').click(function (event) {
                    event.preventDefault();
                    var message = $('#<%= txtMessage.ClientID %>').val();
                    if (message.length > 0 && !$('#<%= txtMessage.ClientID %>').prop('disabled')) {
                        chat.server.sendMessage(sessionId, currentUserId, message);
                        $('#<%= txtMessage.ClientID %>').val('').focus();
                    }
                });
            });

            function loadChatHistory(sessionId) {
                $.ajax({
                    url: 'ChatHistoryHandler.ashx',
                    data: { sessionId: sessionId },
                    dataType: 'json',
                    success: function (data) {
                        messagesList.empty();
                        data.forEach(function (item) {
                            var isSystemMessage = item.SenderId === 0;
                            var senderName = (item.SenderId === 0) ? 'System' : (item.SenderId === currentUserId) ? 'You (Admin)' : 'User';
                            var messageClass = (item.SenderId === currentUserId) ? 'text-right' : 'text-left';
                            var messageAlign = (item.SenderId === currentUserId) ? 'alert-success' : 'alert-secondary';

                            if (isSystemMessage) {
                                messagesList.append('<div class="text-center text-muted py-2"><small>' + item.MessageText + '</small></div>');
                            } else {
                                messagesList.append(
                                    '<div class="' + messageClass + '">' +
                                    '<div class="alert ' + messageAlign + ' d-inline-block rounded-pill">' +
                                    '<strong>' + senderName + ':</strong> ' + item.MessageText +
                                    '</div>' +
                                    '</div>'
                                );
                            }
                        });
                        scrollToBottom();
                    },
                    error: function (xhr) {
                        console.log('Error loading chat history:', xhr.responseText);
                    }
                });
            }

            function scrollToBottom() {
                var chatWindow = $('.chat-window');
                if (chatWindow.length) {
                    chatWindow.scrollTop(chatWindow[0].scrollHeight);
                }
            }
        });
    </script>

</asp:Content>
