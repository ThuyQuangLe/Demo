import { Component } from '@angular/core';
import { ChatAiService } from '../../services/ChatAi.service'; // Đường dẫn tới file service trong ảnh của bạn


@Component({
  selector: 'app-chat-ai',
  
  templateUrl: './chat-ai.component.html',
  styleUrls: ['./ai.component.css']
  
})
export class ChatAiComponent {
  userQuestion: string = '';
  chatHistory: { role: string, text: string }[] = [];
  isLoading: boolean = false;
  isExpanded = false;

  constructor(private chatService: ChatAiService) {}
  toggleChat() {
    this.isExpanded = !this.isExpanded;
  }
  send() {
  if (!this.userQuestion.trim() || this.isLoading) return;

  const question = this.userQuestion;
  this.chatHistory.push({ role: 'user', text: question });
  this.userQuestion = '';
  this.isLoading = true;
  
  this.chatService.sendMessage(question).subscribe({
    next: (res: any) => {
      this.chatHistory.push({ role: 'ai', text: res.answer });
      this.isLoading = false;
    },
    // DÁN ĐOẠN MÃ XỬ LÝ LỖI VÀO ĐÂY
    error: (err) => {
      this.isLoading = false;
      // Kiểm tra lỗi 429 (Too Many Requests / Quota Exceeded)
      if (err.status === 429) {
        this.chatHistory.push({ 
          role: 'ai', 
          text: 'Hệ thống AI đang bận (hết hạn mức miễn phí). Vui lòng thử lại sau ít phút!' 
        });
      } else {
        this.chatHistory.push({ 
          role: 'ai', 
          text: 'Có lỗi kết nối xảy ra. Vui lòng kiểm tra lại server backend.' 
        });
      }
      console.error('Chi tiết lỗi:', err);
    }
  });

  
 }
  
}