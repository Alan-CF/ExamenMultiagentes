import agentpy as ap
from Agent import Agent

class Model(ap.Model):
    def setup(self):
        self.grid = ap.Grid(self, (10, 10))
        self.agents = ap.AgentList(self, 1, Agent)
        self.grid.add_agents(self.agents, positions=[(5, 5)])
        
        # Store all positions from the simulation
        self.all_positions = []

    def step(self):
        for agent in self.agents:
            agent.move()
        
        # Collect positions after each step
        step_positions = []
        for agent in self.agents:
            x, z = self.grid.positions[agent]
            step_positions.append({
                'x': x,
                'z': z,
                'step': self.t
            })
        self.all_positions.append(step_positions)
    
    def get_all_positions(self):
        """Get all positions collected during the simulation"""
        return self.all_positions
            
    def end(self):
        pass