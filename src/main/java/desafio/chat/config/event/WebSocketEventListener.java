package desafio.chat.config.event;

import desafio.chat.controller.dto.websocket.UserPresenceDTO;
import desafio.chat.entity.User;
import desafio.chat.service.UserService;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.context.event.EventListener;
import org.springframework.messaging.simp.SimpMessagingTemplate;
import org.springframework.messaging.simp.stomp.StompHeaderAccessor;
import org.springframework.stereotype.Component;
import org.springframework.web.socket.messaging.SessionConnectedEvent;
import org.springframework.web.socket.messaging.SessionDisconnectEvent;

import java.security.Principal;

@Component
@RequiredArgsConstructor
@Slf4j
public class WebSocketEventListener {

    private final UserService userService;
    private final SimpMessagingTemplate messagingTemplate;

    @EventListener
    public void handleWebSocketConnectListener(SessionConnectedEvent event){
        StompHeaderAccessor accessor = StompHeaderAccessor.wrap(event.getMessage());

        Principal principal = accessor.getUser();

        if (principal != null){
            String email = principal.getName();
            User foundUser = userService.setOnlineUser(email);

            messagingTemplate.convertAndSend(
                "/topic/presence", 
                new UserPresenceDTO(foundUser.getUuid(), foundUser.getUsername(), foundUser.getEmail(), foundUser.getUserStatus())
            );
        }
    }

    @EventListener
    public void handleWebSocketDisconnectListener(SessionDisconnectEvent event){
        StompHeaderAccessor accessor = StompHeaderAccessor.wrap(event.getMessage());

        Principal principal = accessor.getUser();

        if (principal != null){
            String email = principal.getName();
            User foundUser = userService.setOfflineUsers(email);

            messagingTemplate.convertAndSend(
                "/topic/presence", 
                new UserPresenceDTO(foundUser.getUuid(), foundUser.getUsername(), foundUser.getEmail(), foundUser.getUserStatus())
            );
        }
    }
}
