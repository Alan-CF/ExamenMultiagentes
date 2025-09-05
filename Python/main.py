import time
from Model import Model
from SocketSender import SocketSender

parameters = {
    'steps': 20
}

model = None
socket_sender = None

try:
    # First, run the simulation and collect all positions
    print("Running simulation...")
    model = Model(parameters)
    results = model.run()
    print("Simulation completed")
    
    # Get all positions from the simulation
    all_positions = model.get_all_positions()
    print(f"Collected {len(all_positions)} steps of positions")
    
    # Start socket sender
    socket_sender = SocketSender()
    socket_sender.start()
    
    # Send positions every 0.5 seconds
    print("Starting to send positions every 0.5 seconds...")
    for step_positions in all_positions:
        for position in step_positions:
            socket_sender.send_position(position)
        time.sleep(0.5)
    
    print("All positions sent")
    
except KeyboardInterrupt:
    print("Simulation interrupted")
finally:
    if socket_sender:
        # Wait for all positions to be sent before stopping
        print("Waiting for all positions to be sent...")
        while not socket_sender.positions.empty():
            time.sleep(0.1)
        socket_sender.stop()
    time.sleep(1)
