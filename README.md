[![progress-banner](https://backend.codecrafters.io/progress/http-server/38d15b10-8644-4d68-99d7-13a14f49fb4d)](https://app.codecrafters.io/users/codecrafters-bot?r=2qF)

# Building an HTTP Server

Source : CodeCrafters

## TOC

  - [Context](#context)
  - [OSI Model](#osi-model)
  - [TCP](#tcp)
    - [TCP vs UDP](#tcp-vs-udp)
  - [Sockets](#sockets)
    - [Port binding](#port-binding)
    - [TCP Three-Way Handshake](#tcp-three-way-handshake)
  - [HTTP Requests](#http-requests)
  - [HTTP Responses](#http-responses)

## Context

HTTP is the protocol that powers the web. 

The aim of this exercise is to build a HTTP/1.1 server capable of serving multiple clients.

Today, newer, more performing versions exist (HTTP/2, HTTP/3).

These are used by modern complex systems (e.g. Google, Facebook).

But HTTP/1.1 is foundational, remains active (especially in legacy systems) and is used as fallback.

| Feature | HTTP/1.1 | HTTP/2 | HTTP/3 |
|--------|--------|--------|--------|
| **Multiplexing** | ❌ (Head-of-line blocking) | ✅ (Multiple requests over one connection) | ✅ (via QUIC) |
| **Header Compression** | ❌ (Plain text) | ✅ (HPACK) | ✅ (QPACK) |
| **Protocol Format** | Text-based | Binary | Binary (over UDP) |
| **Latency** | Higher | Lower | Lowest (especially on lossy networks) |
| **Security** | Optional TLS | Mandatory TLS | Built-in encryption (QUIC) |

## OSI Model

The OSI model provides a framework separating network communication concerns into seven layers:

| Layer | Name | Example 1 | Example 2 |
|------|------|--------|--------|
| 7 | Application | Browsing a website with HTTP | You click "Send" in your email app |
| 6 | Presentation | Encrypting data using TLS | The message is encrypted (e.g., via TLS) |
| 5 | Session | Establishing a video call session |A communication session is established with the mail server |
| 4 | Transport | Sending data via TCP | Data is split into segments using TCP |
| 3 | Network | Routing packets using IP | IP addresses are added to route the data |
| 2 | Data Link | Transmitting frames over Ethernet | Frames are created with MAC addresses |
| 1 | Physical | Transmitting bits over a Wi-Fi signal | Bits are sent over Wi-Fi or cable |

## TCP

HTTP is an application-layer protocol, while TCP is a transport-layer protocol.

TCP provides a reliable transport system for HTTP to travel on.

HTTP (data) is split up into numbered chunks by TCP.

Chunks are sent over a network and rebuilt on the other side by TCP.

### TCP vs UDP

UDP (User Datagram Protocol) is another transport-layer protocol complementing TCP.

It's not newer; both TCP and UDP emerged at the same time (late 1970s).

UDP is simpler and faster than TCP because it skips some steps like connection setup.

Modern HTTP/3 uses QUIC, a protocol that runs on UDP but with added reliability.

| Feature | TCP | UDP |
|--------|-----|-----|
| **Connection** | Connection-oriented (3-way handshake) | Connectionless ("fire and forget") |
| **Reliability** | Guaranteed delivery and order | No guarantees — packets may be lost or arrive out of order |
| **Speed** | Slower due to overhead | Faster, minimal overhead |
| **Use Cases** | Web browsing, email, file transfer | DNS, VoIP, online gaming, live streaming |

## Sockets

A socket is an endpoint for communication between two machines.

They allow to send and receive data using protocols like TCP or UDP.

Like a phone call, the IP address is the number, the port is the extension, and the socket is the call itself.

### Port binding

Many services can run on a same IP address.

For data to be routed reliably to each service, they are assigned unique ports.

Servers listen on ports:

```csharp
TcpListener server = new TcpListener(IPAddress.Any, 4221);
```

### TCP Three-Way Handshake

To setup the connection, TCP uses a three-way "handshake":

- Client: “Hi, I’d like to talk.” (**SYN**)
- Server: “Got it — I’m ready too.” (**SYN-ACK**)
- Client: “Great, we’re connected.” (**ACK**) 

Only then can data be transferred.

```csharp
_listener.Start() // Phone is on, waiting for a call
_listener.AcceptSocket(); // Does handshake and picks up the call
```

## HTTP Requests

```terminal
GET /echo/abc HTTP/1.1\r\nHost: localhost:4221\r\nUser-Agent: curl/7.64.1\r\nAccept: */*\r\n\r\n
```

## HTTP Responses

```terminal
// Status line
HTTP/1.1 200 OK
\r\n                          // CRLF that marks the end of the status line

// Headers
Content-Type: text/plain\r\n  // Header that specifies the format of the response body
Content-Length: 3\r\n         // Header that specifies the size of the response body, in bytes
\r\n                          // CRLF that marks the end of the headers

// Response body
abc                           // The string from the request
```

## Compression

`Accept-Encoding` is a header used to specify compression scheme.

The server uses the scheme to compress and sends a `Content-Encoding` header in the response to indicate the compression used.

