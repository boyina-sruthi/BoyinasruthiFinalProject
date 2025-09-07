import { Component, OnInit } from '@angular/core';
import { MessageService, Message, CreateMessage } from '../../services/message.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-messages',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './messages.component.html',
  styleUrls: ['./messages.component.css']
})
export class MessagesComponent implements OnInit {
  inbox: Message[] = [];
  sent: Message[] = [];
  showSendForm: boolean = false;
  showReplyForm: { [key: number]: boolean } = {};
  newMessage: CreateMessage = {
    receiverId: 0,
    content: ''
  };
  replyContent: { [key: number]: string } = {};

  constructor(private messageService: MessageService) {}

  ngOnInit() {
    this.loadMessages();
  }

  loadMessages() {
    this.messageService.getInbox().subscribe({
      next: (data) => {
        this.inbox = data;
      },
      error: (error) => {
        console.error('Error loading inbox', error);
      }
    });

    this.messageService.getSent().subscribe({
      next: (data) => {
        this.sent = data;
      },
      error: (error) => {
        console.error('Error loading sent', error);
      }
    });
  }

  toggleSendForm() {
    this.showSendForm = !this.showSendForm;
    if (!this.showSendForm) {
      this.newMessage = { receiverId: 0, content: '' };
    }
  }

  toggleReplyForm(messageId: number) {
    this.showReplyForm[messageId] = !this.showReplyForm[messageId];
    if (!this.showReplyForm[messageId]) {
      this.replyContent[messageId] = '';
    }
  }

  sendMessage() {
    if (!this.newMessage.receiverId || !this.newMessage.content.trim()) {
      alert('Please fill in all fields');
      return;
    }

    this.messageService.send(this.newMessage).subscribe({
      next: () => {
        alert('Message sent successfully!');
        this.newMessage = { receiverId: 0, content: '' };
        this.showSendForm = false;
        this.loadMessages();
      },
      error: (error) => {
        console.error('Error sending message', error);
        alert('Failed to send message');
      }
    });
  }

  replyToMessage(messageId: number) {
    const content = this.replyContent[messageId];
    if (!content || !content.trim()) {
      alert('Please enter a reply message');
      return;
    }

    this.messageService.reply(messageId, content).subscribe({
      next: () => {
        alert('Reply sent successfully!');
        this.replyContent[messageId] = '';
        this.showReplyForm[messageId] = false;
        this.loadMessages();
      },
      error: (error) => {
        console.error('Error sending reply', error);
        alert('Failed to send reply');
      }
    });
  }
}
