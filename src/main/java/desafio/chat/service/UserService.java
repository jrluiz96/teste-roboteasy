package desafio.chat.service;

import desafio.chat.controller.dto.auth.RegisterRequestDTO;
import desafio.chat.controller.dto.user.UserResponseDTO;
import desafio.chat.entity.User;
import desafio.chat.entity.enums.UserStatus;
import desafio.chat.exceptions.UserNotFoundException;
import desafio.chat.repository.UserRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;
import java.util.UUID;

@Service
@RequiredArgsConstructor
public class UserService {

    private final UserRepository repository;
    private final PasswordEncoder encoder;

    public UserResponseDTO createUser(RegisterRequestDTO registerRequestDTO){
        User user = new User();

        user.setUsername(registerRequestDTO.name());
        user.setEmail(registerRequestDTO.email());
        user.setPassword(encoder.encode(registerRequestDTO.password()));
        user.setUserStatus(UserStatus.ONLINE);
        user.setLastSeen(LocalDateTime.now());

        repository.save(user);

        return new UserResponseDTO(user.getUuid(), user.getUsername(), user.getEmail(), user.getUserStatus(), user.getLastSeen());
    }

    public List<UserResponseDTO> getAll(){
        return repository.findAll().stream().map(u-> new UserResponseDTO(u.getUuid(),
                u.getUsername(), u.getEmail(), u.getUserStatus(), u.getLastSeen())).toList();
    }

    public User loadUserByUsername(String email) throws UserNotFoundException{
        return repository.findByEmail(email).orElseThrow(()-> new UserNotFoundException("No user found with email: "+ email));
    }

    public User findById(UUID id) throws UserNotFoundException {
        return repository.findById(id).orElseThrow(()-> new UserNotFoundException("No user found with id: "+ id));
    }

    public boolean existsByEmail(String email){
        return repository.existsByEmail(email);
    }

    public List<UserResponseDTO> getOnlineUsers(){
        return repository.findByUserStatus(UserStatus.ONLINE).stream().map(u -> new UserResponseDTO(u.getUuid(),
                u.getUsername(), u.getEmail(), u.getUserStatus(), u.getLastSeen())).toList();
    }

    public User setOfflineUsers(String email){
        User user = repository.findByEmail(email).orElseThrow(()-> new UserNotFoundException("No user with email: "+email));
        user.setUserStatus(UserStatus.OFFLINE);
        repository.save(user);

        return user;
    }

    public User setOnlineUser(String email){
        User user = repository.findByEmail(email).orElseThrow(()-> new UserNotFoundException("No user with email: "+email));
        user.setUserStatus(UserStatus.ONLINE);
        user.setLastSeen(LocalDateTime.now());
        repository.save(user);

        return user;
    }
}
