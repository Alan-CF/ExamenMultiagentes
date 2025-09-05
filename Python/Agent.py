import agentpy as ap

class Agent(ap.Agent):
    def move(self):
        self.speed = self.model.random.choice([1, 2])
        self.direction = self.model.random.choice([0, 1, 2, 3])

        # Direction: 0=Up, 1=Right, 2=Down, 3=Left
        deltas = [(0, -1), (1, 0), (0, 1), (-1, 0)]
        dx, dz = deltas[self.direction]

        # Get current position from grid
        x, z = self.model.grid.positions[self]

        # Compute new position with wraparound
        new_x = (x + dx * self.speed) % self.model.grid.shape[0]
        new_y = (z + dz * self.speed) % self.model.grid.shape[1]
        new_position = (new_x, new_y)

        print(f" Agent new pos: {new_position}")
        self.model.grid.move_to(self, new_position)