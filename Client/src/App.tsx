import { useEffect, useState } from "react";
import "./App.css";
import { List, ListItem, ListItemText, Typography } from "@mui/material";
import axios from "axios";

function App() {
  const [activities, setactivity] = useState<Activity[]>([]);

  useEffect(() => {
    axios.get<Activity[]>("https://localhost:44342/api/activities")
      .then((response) => setactivity(response.data));
  }, []);
  return (
    <>
      <Typography variant="h3">Reactivities</Typography>
      <List>
        {activities.map((activity) => {
          return (
            <ListItem key={activity.id}>
              <ListItemText>{activity.title}</ListItemText>
            </ListItem>
          );
        })}
      </List>
    </>
  );
}

export default App;
