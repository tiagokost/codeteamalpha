import { Box } from '@mui/system'
import React from 'react'
import { Typography } from '@mui/material'

const Help = () => {
    return(
        <Box sx={{ 
            margin: '100' }}>

            <Box>
              <Typography variant="h3" gutterBottom component="div">
                  Manual do Sistema
              </Typography>
            </Box>
            <Box>
              <Typography sx={{ maxWidth: '70%'}} variant="h5" gutterBottom component="div">
                Em desenvolvimento
              </Typography>
            </Box>
        </Box>
        )
    
}

export default Help
