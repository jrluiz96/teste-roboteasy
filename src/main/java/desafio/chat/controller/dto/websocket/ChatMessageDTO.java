package desafio.chat.controller.dto.websocket;

import java.time.LocalDateTime;
import java.util.UUID;

public record ChatMessageDTO(UUID id, UUID senderId, UUID receiverId, String content, LocalDateTime timeStamp) {
}
