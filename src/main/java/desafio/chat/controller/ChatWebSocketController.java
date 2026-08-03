package desafio.chat.controller;

import desafio.chat.controller.dto.websocket.ChatMessageDTO;
import desafio.chat.entity.User;
import desafio.chat.service.ChatMessageService;
import desafio.chat.service.UserService;
import lombok.RequiredArgsConstructor;
import org.springframework.messaging.handler.annotation.MessageMapping;
import org.springframework.messaging.handler.annotation.Payload;
import org.springframework.messaging.simp.SimpMessagingTemplate;
import org.springframework.stereotype.Controller;

@Controller
@RequiredArgsConstructor
public class ChatWebSocketController {

    private final ChatMessageService chatMessageService;
    private final UserService userService;
    private final SimpMessagingTemplate template;

    @MessageMapping("/chat.sendMessage")
    public void processPrivateMessage(@Payload ChatMessageDTO chatMessageDTO) {
        // 1. Salva a mensagem no PostgreSQL
        ChatMessageDTO savedMessage = chatMessageService.saveMessage(chatMessageDTO);

        // 2. Busca o destinatário para obter seu e-mail (usado como chave de sessão do WebSocket STOMP)
        User receiver = userService.findById(chatMessageDTO.receiverId());

        // 3. Envia a mensagem em tempo real para a fila do destinatário: /user/{email}/queue/messages
        template.convertAndSendToUser(receiver.getEmail(), "/queue/messages", savedMessage);
    }
}
