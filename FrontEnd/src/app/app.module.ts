import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { ReactiveFormsModule, FormsModule } from '@angular/forms'; // Thêm FormsModule ở đây

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { HolidayListComponent } from './components/holiday-list/holiday-list.component';
import { ChatAiComponent } from './components/chatbox/chat-ai.component'; // Import ChatAiComponent

@NgModule({
  declarations: [
    AppComponent,
    HolidayListComponent,
    ChatAiComponent // KHAI BÁO ChatAiComponent vào đây
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    ReactiveFormsModule,
    FormsModule // QUAN TRỌNG: Thêm vào để hết lỗi ngModel
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }