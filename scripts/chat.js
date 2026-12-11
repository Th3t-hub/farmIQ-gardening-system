$(function () {
    var chat = $.connection.chatHub;
    var currentUserId = parseInt($('#hdnUserId').val());
    var messagesList = $('#messagesList');

    chat.client.receiveMessage = function (senderId, message) {
        var isSystemMessage = senderId === 0;
        var senderName = (senderId === 0) ? 'System' : (senderId === currentUserId) ? 'You' : 'Admin';
        var messageClass = (senderId === currentUserId) ? 'text-right' : 'text-left';
        var messageAlign = (senderId === currentUserId) ? 'alert-success' : 'alert-secondary';

        if (isSystemMessage) {
            messagesList.append('<div class="text-center text-muted py-2"><small>' + message + '</small></div>');

            if (message.includes("closed")) {
                $('#txtMessage').prop('disabled', true);
                $('#btnSend').prop('disabled', true);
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
        var sessionId = $('#hdnSessionId').val();
        if (sessionId && sessionId !== '0') {
            chat.server.joinSession(parseInt(sessionId));
            loadChatHistory(parseInt(sessionId), currentUserId);
        }

        $('#btnSend').click(function (event) {
            event.preventDefault();
            var message = $('#txtMessage').val();
            if (message.length > 0 && !$('#txtMessage').prop('disabled')) {
                var sessionId = parseInt($('#hdnSessionId').val());
                chat.server.sendMessage(sessionId, currentUserId, message);
                $('#txtMessage').val('').focus();
            }
        });
    });

    window.loadChatHistory = function (sessionId, userId) {
        currentUserId = userId;
        $.ajax({
            url: 'ChatHistoryHandler.ashx',
            type: 'GET',
            data: { sessionId: sessionId },
            dataType: 'json',
            success: function (data) {
                messagesList.empty();
                $.each(data, function (index, item) {
                    var isSystemMessage = item.SenderId === 0;
                    var senderName = (item.SenderId === 0) ? 'System' : (item.SenderId === currentUserId) ? 'You' : 'Admin';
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
    };

    function scrollToBottom() {
        var chatWindow = $('.chat-window');
        if (chatWindow.length) {
            chatWindow.scrollTop(chatWindow[0].scrollHeight);
        }
    }
});