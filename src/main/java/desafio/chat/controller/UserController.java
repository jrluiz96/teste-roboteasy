package desafio.chat.controller;


import desafio.chat.controller.dto.user.UserResponseDTO;
import desafio.chat.entity.User;
import desafio.chat.service.UserService;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("/api/users")
@RequiredArgsConstructor
public class UserController {

    private final UserService userService;

    @GetMapping
    public  ResponseEntity<List<UserResponseDTO>> getAllUsers(){

        return ResponseEntity.ok(userService.getAll());
    }

    
    @GetMapping("/online")
    public ResponseEntity<List<UserResponseDTO>> getOnlineUsers(){

        return ResponseEntity.ok(userService.getOnlineUsers());
    }

}
