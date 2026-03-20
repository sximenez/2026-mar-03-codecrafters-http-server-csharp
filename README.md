[![progress-banner](https://backend.codecrafters.io/progress/http-server/38d15b10-8644-4d68-99d7-13a14f49fb4d)](https://app.codecrafters.io/users/codecrafters-bot?r=2qF)

# Building an HTTP Server

Source : CodeCrafters

---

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
  - [Stages](#stages)
    - [Stage 1 — Bind to a port](#stage-1--bind-to-a-port)
    - [Stage 2 — Respond with 200](#stage-2--respond-with-200)
    - [Stage 3 — Extract URL path](#stage-3--extract-url-path)
    - [Stage 4 — Respond with body](#stage-4--respond-with-body)
    - [Stage 5 — Read headers](#stage-5--read-headers)
    - [Stage 6 — Concurrent connections](#stage-6--concurrent-connections)
    - [Stage 7 — Return a file](#stage-7--return-a-file)
    - [Stage 8 — Read request body](#stage-8--read-request-body)
    - [Stage 9 — Compression headers](#stage-9--compression-headers)
    - [Stage 10 — Gzip compression](#stage-10--gzip-compression)
    - [Stage 11 — Persistent connections](#stage-11--persistent-connections)
    - [Stage 12 — Connection closure](#stage-12--connection-closure)
  - [Architecture](#architecture)
  - [Conclusion](#conclusion)

---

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

---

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

---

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

---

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

---

## HTTP Requests

```
GET /echo/abc HTTP/1.1\r\n
Host: localhost:4221\r\n
User-Agent: curl/7.64.1\r\n
Accept: */*\r\n
\r\n
```

Structure: `{verb} {path} {version}\r\n{headers}\r\n\r\n{body}`

`\r\n` (CRLF) terminates each line.

A blank line (`\r\n\r\n`) separates headers from body.

---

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

---

## Compression

`Accept-Encoding` is a header used to specify compression scheme.

The server uses the scheme to compress and sends a `Content-Encoding` header in the response to indicate the compression used.

---

## Stages

### Stage 1 — Bind to a port

```csharp
TcpListener server = new TcpListener(IPAddress.Any, 4221);
server.Start();
Socket client = server.AcceptSocket(); // blocks until a client connects
```

### Stage 2 — Respond with 200

```
HTTP/1.1 200 OK\r\n\r\n
```

### Stage 3 — Extract URL path

```
GET /unknown HTTP/1.1  →  first token = verb, second = path
```

### Stage 4 — Respond with body

```
GET /echo/hello  →  body = "hello", Content-Length: 5
```

### Stage 5 — Read headers

`User-Agent` header → return it as the response body on `/user-agent`.

### Stage 6 — Concurrent connections

```csharp
Socket client = server.AcceptSocket();
Task.Run(() => { using (client) Handle(client); }); // Task.Run allows to handle multiple clients concurrently
```

### Stage 7 — Return a file

Access file via `string[] args` `--directory` flag.

```
GET /files/notes.txt  →  read file, return as application/octet-stream
```

### Stage 8 — Read request body

```
POST /files/notes.txt  →  write request body to disk, return 201
```

### Stage 9 — Compression headers

Check `Accept-Encoding: gzip`.

Return `Content-Encoding: gzip` in the response if found in request.

### Stage 10 — Gzip compression

```csharp
byte[] headers = Encoding.UTF8.GetBytes(headerStr);
return [.. headers, .. compressedBody];
```

`Content-Length` must reflect the compressed byte count, not the original string length.

### Stage 11 — Persistent connections

```csharp
while (true) // Allows to handle multiple requests over the same connection (persistent connection)
{
    int bytes = socket.Receive(buffer);
    if (bytes == 0) // Close the connection if nothing is received
    {
        yield break;
    }
    
    yield return Request.ParseFromString(...);
}
```

### Stage 12 — Connection closure

```csharp
if (response.Connection == "close")
{
    break;
}
```

---

## Architecture

```
Program.cs       →  TcpListener loop, Task.Run per client
Handler.cs       →  ReceiveRequest (socket loop) + HandleMultiple (routing)
Request.cs       →  ParseFromString (raw string → typed object)
Response.cs      →  Factory methods per route + ToBytes() for serialization
```

## Conclusion
 
| Description | Skill |
|---|---|
| Parse raw HTTP/1.1 bytes, route requests, and serialize responses. | Protocol implementation |
| Stream requests across a persistent connection using `Task.Run`, `while(true)` and `yield return`. | Iterators |
| Unit test Request, Handler and Response logic. | Testability |