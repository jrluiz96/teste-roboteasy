package desafio.chat.controller.dto.websocket;

import desafio.chat.entity.enums.UserStatus;

import java.util.UUID;

public record UserPresenceDTO(UUID uuid, String name, String email, UserStatus userStatus) {
}
