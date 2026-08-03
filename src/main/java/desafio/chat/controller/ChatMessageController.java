package desafio.chat.controller;

import desafio.chat.controller.dto.websocket.ChatMessageDTO;
import desafio.chat.entity.User;
import desafio.chat.service.ChatMessageService;
import desafio.chat.service.UserService;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.security.core.Authentication;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;
import java.util.UUID;

@RestController
@RequestMapping("/api/messages")
@RequiredArgsConstructor
public class ChatMessageController {

    private final ChatMessageService service;

    private final UserService userService;

    @GetMapping("{contactId}")
    public ResponseEntity<List<ChatMessageDTO>> getChatHistory(@PathVariable UUID contactId, Authentication authentication){

        String email = authentication.getName();

        User user = userService.loadUserByUsername(email);

        List<ChatMessageDTO> history = service.getChatHistory(user.getUuid(), contactId);

        return ResponseEntity.ok(history);
    }


}
