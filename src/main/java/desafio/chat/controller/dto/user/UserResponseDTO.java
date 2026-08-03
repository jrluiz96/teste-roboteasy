package desafio.chat.controller.dto.user;

import desafio.chat.entity.enums.UserStatus;

import java.time.LocalDateTime;
import java.util.UUID;

public record UserResponseDTO (UUID id, String username, String email, UserStatus userStatus, LocalDateTime lastSeen) {

}
