package desafio.chat.controller.dto.auth;

import desafio.chat.controller.dto.user.UserResponseDTO;

public record AuthResponseDTO(String token, UserResponseDTO user) {
}
