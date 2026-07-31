package desafio.chat.service;

import desafio.chat.controller.dto.websocket.ChatMessageDTO;
import desafio.chat.entity.ChatMessage;
import desafio.chat.entity.User;
import desafio.chat.entity.enums.MessageStatus;
import desafio.chat.exceptions.UserNotFoundException;
import desafio.chat.repository.ChatMessageRepository;
import desafio.chat.repository.UserRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;
import java.util.UUID;

@Service
@RequiredArgsConstructor
public class ChatMessageService {

    private final ChatMessageRepository repository;

    private final UserRepository userRepository;

    public ChatMessageDTO saveMessage(ChatMessageDTO dto){
        User user1 = userRepository.findById(dto.senderId()).orElseThrow(()-> new UserNotFoundException("Sender not found"));

        User user2 = userRepository.findById(dto.receiverId()).orElseThrow(()-> new UserNotFoundException("Receiver not found"));

        ChatMessage message= new ChatMessage();
        message.setSender(user1);
        message.setReceiver(user2);
        message.setContent(dto.content());
        message.setTimeStamp(LocalDateTime.now());
        message.setStatus(MessageStatus.SENT);

        ChatMessage savedMessage = repository.save(message);

        return new ChatMessageDTO(savedMessage.getMessageId(), savedMessage.getSender().getUuid(), savedMessage.getReceiver().getUuid(),
                                                        savedMessage.getContent(), savedMessage.getTimeStamp());
    }


    public List<ChatMessageDTO> getChatHistory(User user1, User user2){
        List<ChatMessage> messageHistory = repository.findChatHistory(user1, user2);

        return messageHistory.stream().map(m -> new ChatMessageDTO(m.getMessageId(),
                m.getSender().getUuid(),
                m.getReceiver().getUuid(),
                m.getContent(),
                m.getTimeStamp()))
                .toList();
    }

    public List<ChatMessageDTO> getChatHistory(UUID senderId, UUID receiverid){

        User sender = userRepository.findById(senderId).orElseThrow(()-> new UserNotFoundException("Sender not found"));

        User receiver = userRepository.findById(receiverid).orElseThrow(()-> new UserNotFoundException("Receiver not found"));

        List<ChatMessage> messageHistory = repository.findChatHistory(sender, receiver);

        return messageHistory.stream().map(m -> new ChatMessageDTO(m.getMessageId(),
                        m.getSender().getUuid(),
                        m.getReceiver().getUuid(),
                        m.getContent(),
                        m.getTimeStamp()))
                .toList();
    }
}
