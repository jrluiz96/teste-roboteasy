package desafio.chat.repository;

import desafio.chat.entity.User;
import desafio.chat.entity.enums.UserStatus;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.Optional;
import java.util.UUID;

public interface UserRepository extends JpaRepository<User, UUID> {
    Optional<User> findByEmail(String email);
    boolean existsByEmail(String email);
    int countByUserStatus(UserStatus userStatus);
}
