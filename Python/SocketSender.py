import socket
import json
import threading
import queue
import time

# Simple TCP socket sender in a separate thread
class SocketSender:
    def __init__(self, host="localhost", port=8765):
        self.host = host
        self.port = port
        self.positions = queue.Queue()
        self.running = False
        self.socket = None
        
    def start(self):
        self.running = True
        self.thread = threading.Thread(target=self._run_sender, daemon=True)
        self.thread.start()
        
    def stop(self):
        self.running = False
        if self.socket:
            self.socket.close()
            self.socket = None
        
    def send_position(self, position_data):
        self.positions.put(position_data)
        
    def _run_sender(self):
        try:
            self.socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
            self.socket.connect((self.host, self.port))
            print(f"Connected to TCP server at {self.host}:{self.port}")
            
            while True:
                try:
                    # Use timeout to periodically check if we should stop
                    data = self.positions.get(timeout=0.5)
                    message = json.dumps(data) + '\n'  # Add newline delimiter
                    self.socket.send(message.encode('utf-8'))
                    print(f"Sent: {data}")
                except queue.Empty:
                    # If queue is empty and we're told to stop, exit
                    if not self.running:
                        break
                except (ConnectionResetError, BrokenPipeError):
                    print("Connection lost")
                    break
                
        except Exception as e:
            print(f"Socket error: {e}")