package desafio.chat.entity;

import desafio.chat.entity.enums.MessageStatus;
import jakarta.persistence.*;
import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.UUID;

@Entity
@Getter
@Setter
@NoArgsConstructor
@AllArgsConstructor
@Table(name = "messages")
public class ChatMessage {
    @Id
    @GeneratedValue(strategy = GenerationType.UUID)
    private UUID messageId;

    @ManyToOne
    @JoinColumn(name = "sender_uuid")
    private User sender;

    @ManyToOne
    @JoinColumn(name = "receiver_uuid")
    private User receiver;

    private String content;

    private LocalDateTime timeStamp;

    @Enumerated(EnumType.STRING)
    private MessageStatus status;


}
