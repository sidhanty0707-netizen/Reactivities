import { List, ListItem, ListItemText, Typography } from "@mui/material";
import axios from "axios";
import { useEffect, useState } from "react";

function App() {
  const [activities, setActivities] = useState<Activity[]>([]);

  useEffect(() => {
    // fetch('https://localhost:5001/api/activities') // adjust port if needed
    //   .then(response => response.json())
    //   .then(data => setActivities(data))
    //   .catch(err => console.error("Fetch error:", err));


//axios for data fetching
 axios.get<Activity[]>('https://localhost:5001/api/activities')
     .then(response =>setActivities(response.data))
   


      return () =>{}
  }, []);

  const title = "Welcome to Activities";

  return (
    <>
      <Typography variant="h3">{title}</Typography>
      <List>
        {activities.map(activity => (
          <ListItem key={activity.id}><ListItemText>{activity.title}</ListItemText></ListItem>
        ))}
      </List>
    </>
  );
}

export default App;
