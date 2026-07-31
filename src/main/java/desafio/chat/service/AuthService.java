package desafio.chat.service;


import desafio.chat.config.security.SecurityConfig;

import desafio.chat.controller.dto.auth.AuthResponseDTO;
import desafio.chat.controller.dto.auth.LoginRequestDTO;
import desafio.chat.controller.dto.auth.RegisterRequestDTO;
import desafio.chat.controller.dto.user.UserResponseDTO;
import desafio.chat.entity.User;
import desafio.chat.exceptions.DuplicateUserException;
import lombok.RequiredArgsConstructor;
import org.springframework.security.authentication.BadCredentialsException;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;

@Service
@RequiredArgsConstructor
public class AuthService {

    private final UserService userService;
    private final PasswordEncoder encoder;
    private final TokenService tokenService;

    public AuthResponseDTO signInUser(RegisterRequestDTO registerRequestDTO){

        if (userService.existsByEmail(registerRequestDTO.email())){
            throw new DuplicateUserException("Email already in use!");
        }

        UserResponseDTO responseDTO = userService.createUser(registerRequestDTO);
        LoginRequestDTO loginRequestDTO = new LoginRequestDTO(responseDTO.email(), registerRequestDTO.password());

        return logInUser(loginRequestDTO);
    }


    public AuthResponseDTO logInUser(LoginRequestDTO dto){
        User foundUser = userService.loadUserByUsername(dto.email());
        if (encoder.matches(dto.password(), foundUser.getPassword())){
            String token = tokenService.generateToken(foundUser);

            return new AuthResponseDTO(token, new UserResponseDTO(foundUser.getUuid(),
                    foundUser.getUsername(),
                    foundUser.getEmail(),
                    foundUser.getUserStatus(),
                    foundUser.getLastSeen()));
        }

        throw new BadCredentialsException("Invalid email or password!");
    }

}
